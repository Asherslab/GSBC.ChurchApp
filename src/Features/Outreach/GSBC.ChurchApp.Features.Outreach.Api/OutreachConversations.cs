using Grpc.Core;
using GSBC.ChurchApp.Features.Outreach.Api.Data;
using GSBC.ChurchApp.Features.Outreach.Contracts;
using Microsoft.EntityFrameworkCore;

namespace GSBC.ChurchApp.Features.Outreach.Api;

internal sealed class OutreachConversations(
    OutreachDbContext db,
    OutreachPublisher publisher,
    OutreachSettingsStore settingsStore,
    OutreachMinistries ministries,
    OutreachNames names,
    OutreachTelling telling,
    TimeProvider time)
{
    public async Task RecordAsync(Guid install, Guid? user, Conversation asked, CancellationToken cancellationToken)
    {
        Guid id = Guid.TryParse(asked.Id, out Guid given) && given != Guid.Empty ? given : throw Invalid("A conversation needs its id.");
        DateTime now = Now;
        ConversationRecord? conversation = await db.Conversations.FirstOrDefaultAsync(found => found.Id == id, cancellationToken);
        if (conversation is not null && !Owns(conversation, install, user))
            throw new RpcException(new Status(StatusCode.PermissionDenied, "That conversation was recorded by someone else."));
        bool wasFollowUp = conversation?.FollowUpWanted ?? false;
        if (conversation is null)
        {
            int today = await db.Conversations.CountAsync(found => found.InstallId == install && found.At > now - OutreachLimits.Day, cancellationToken);
            OutreachLimits.Check(today, OutreachLimits.ConversationsPerDay, "conversations");
            conversation = new ConversationRecord
            {
                Id = id, InstallId = install, UserId = user, At = ConversationRules.WhenSaid(asked.At, now),
                WalkId = Guid.TryParse(asked.WalkId, out Guid walk) ? walk : null, LogId = Guid.TryParse(asked.LogId, out Guid log) ? log : null,
            };
            db.Conversations.Add(conversation);
        }
        conversation.CampaignId = await CampaignAsync(asked.Campaign, cancellationToken);
        ConversationRules.Apply(conversation, asked);
        conversation.ChangedAt = now;
        await PublishAsync(conversation, now, cancellationToken);
        if (wasFollowUp || conversation.FollowUpWanted)
            await publisher.DeskAsync("follow-up", id, now, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        if (conversation.FollowUpWanted && !wasFollowUp)
            await telling.FollowUpAsync(conversation, cancellationToken);
        else if (wasFollowUp && !conversation.FollowUpWanted)
            await telling.SettleFollowUpAsync(id, cancellationToken);
    }

    public async Task ForgetAsync(Guid install, Guid? user, MarkRef mark, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(mark.Id, out Guid id) || await db.Conversations.FirstOrDefaultAsync(found => found.Id == id, cancellationToken) is not { } conversation
            || !Owns(conversation, install, user))
            return;
        await RemoveAsync(conversation, cancellationToken);
    }

    public async Task MarkOwnAsync(Guid install, Guid? user, PrayerPointMark mark, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(mark.Id, out Guid id) || await db.Conversations.FirstOrDefaultAsync(found => found.Id == id, cancellationToken) is not { } conversation
            || !Owns(conversation, install, user))
            return;
        await MarkAsync(conversation, mark, user, cancellationToken);
    }

    public async Task ChangeAsync(Guid by, PrayerPointChange change, CancellationToken cancellationToken)
    {
        await ministries.CheckAsync(change.MinistryId, cancellationToken);
        if (!Guid.TryParse(change.Mark.Id, out Guid id) || await db.Conversations.FirstOrDefaultAsync(found => found.Id == id, cancellationToken) is not { } conversation)
            throw new RpcException(new Status(StatusCode.NotFound, "That prayer point isn't there any more."));
        await MarkAsync(conversation, change.Mark, by, cancellationToken);
    }

    public async Task DeleteAsync(ThingRef thing, CancellationToken cancellationToken)
    {
        await ministries.CheckAsync(thing.MinistryId, cancellationToken);
        if (Guid.TryParse(thing.Id, out Guid id) && await db.Conversations.FirstOrDefaultAsync(found => found.Id == id, cancellationToken) is { } conversation)
            await RemoveAsync(conversation, cancellationToken);
    }

    public async Task<PrayerList> PrayerListAsync(string ministryId, CancellationToken cancellationToken)
    {
        await ministries.CheckAsync(ministryId, cancellationToken);
        DateTime now = Now;
        int months = (await settingsStore.GetAsync(cancellationToken)).PrayerListMonths;
        List<ConversationRecord> points = (await db.Conversations.AsNoTracking().Where(conversation => conversation.PrayerPoint != "" && conversation.RetiredAt == null)
                .OrderByDescending(conversation => conversation.At).ToListAsync(cancellationToken))
            .Where(conversation => ConversationRules.OnPrayerList(conversation, now, months)).ToList();
        return await ListAsync(points, cancellationToken);
    }

    public async Task<PrayerList> RetiredAsync(string ministryId, CancellationToken cancellationToken)
    {
        await ministries.CheckAsync(ministryId, cancellationToken);
        return await ListAsync(await db.Conversations.AsNoTracking().Where(conversation => conversation.PrayerPoint != "" && conversation.RetiredAt != null)
            .OrderByDescending(conversation => conversation.RetiredAt).ToListAsync(cancellationToken), cancellationToken);
    }

    public async Task<FollowUps> FollowUpsAsync(string ministryId, CancellationToken cancellationToken)
    {
        await ministries.CheckAsync(ministryId, cancellationToken);
        List<ConversationRecord> followUps = await db.Conversations.AsNoTracking().Where(conversation => conversation.FollowUpWanted)
            .OrderBy(conversation => conversation.FollowedUpAt != null).ThenByDescending(conversation => conversation.At).ToListAsync(cancellationToken);
        IReadOnlyDictionary<Guid, string> known = await names.OfAsync(followUps.Select(followUp => followUp.UserId), cancellationToken);
        return new FollowUps { Lines = [.. followUps.Select(followUp => OutreachViews.FollowUp(followUp, OutreachNames.Short(followUp.UserId, known)))] };
    }

    public async Task FollowUpDoneAsync(FollowUpDone done, CancellationToken cancellationToken)
    {
        await ministries.CheckAsync(done.MinistryId, cancellationToken);
        if (!Guid.TryParse(done.Id, out Guid id)
            || await db.Conversations.FirstOrDefaultAsync(found => found.Id == id && found.FollowUpWanted, cancellationToken) is not { } followUp)
            return;
        DateTime now = Now;
        followUp.FollowedUpAt = done.Done ? followUp.FollowedUpAt ?? now : null;
        followUp.ChangedAt = now;
        publisher.Conversation(followUp, now);
        await publisher.DeskAsync("follow-up", id, now, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        if (done.Done)
            await telling.SettleFollowUpAsync(id, cancellationToken);
    }

    public async Task PublishAsync(ConversationRecord conversation, DateTime now, CancellationToken cancellationToken)
    {
        publisher.Conversation(conversation, now);
        int months = (await settingsStore.GetAsync(cancellationToken)).PrayerListMonths;
        await publisher.PrayerAsync(conversation,
            ConversationRules.OnPrayerList(conversation, now, months) ? OutreachViews.Prayer(conversation, await names.ShortAsync(conversation.UserId, cancellationToken)) : null,
            now, cancellationToken);
    }

    public async Task RemoveAsync(ConversationRecord conversation, CancellationToken cancellationToken)
    {
        DateTime now = Now;
        db.Conversations.Remove(conversation);
        publisher.ConversationGone(conversation.Id, conversation.UserId, now);
        await publisher.PrayerAsync(conversation, null, now, cancellationToken);
        if (conversation.FollowUpWanted)
            await publisher.DeskAsync("follow-up", conversation.Id, now, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        if (conversation.FollowUpWanted)
            await telling.SettleFollowUpAsync(conversation.Id, cancellationToken);
    }

    private async Task MarkAsync(ConversationRecord conversation, PrayerPointMark mark, Guid? by, CancellationToken cancellationToken)
    {
        DateTime now = Now;
        ConversationRules.Mark(conversation, mark, by, now);
        conversation.ChangedAt = now;
        await PublishAsync(conversation, now, cancellationToken);
        await publisher.DeskAsync("prayer", conversation.Id, now, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task<PrayerList> ListAsync(List<ConversationRecord> points, CancellationToken cancellationToken)
    {
        IReadOnlyDictionary<Guid, string> known = await names.OfAsync(points.Select(point => point.UserId), cancellationToken);
        return new PrayerList { Points = [.. points.Select(point => OutreachViews.Prayer(point, OutreachNames.Short(point.UserId, known)))] };
    }

    private async Task<Guid> CampaignAsync(string asked, CancellationToken cancellationToken) =>
        Guid.TryParse(asked, out Guid chosen) && await db.Campaigns.AnyAsync(found => found.Id == chosen, cancellationToken) ? chosen : OutreachCampaigns.GeneralId;

    private static bool Owns(ConversationRecord conversation, Guid install, Guid? user) =>
        conversation.InstallId == install || (user is not null && conversation.UserId == user);

    private DateTime Now => time.GetUtcNow().UtcDateTime;

    private static RpcException Invalid(string message) => new(new Status(StatusCode.InvalidArgument, message));
}

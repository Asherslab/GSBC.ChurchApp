using GSBC.ChurchApp.Features.Outreach.Api.Data;
using GSBC.ChurchApp.Platform.Api.People;
using Microsoft.EntityFrameworkCore;

namespace GSBC.ChurchApp.Features.Outreach.Api;

internal sealed class OutreachPersonData(OutreachDbContext db, OutreachPublisher publisher, OutreachConversations conversations, TimeProvider time) : IPersonData
{
    public async Task ForgetAsync(Guid userId, CancellationToken cancellationToken)
    {
        DateTime now = time.GetUtcNow().UtcDateTime;
        foreach (WalkRecord walk in await db.Walks.Where(walk => walk.UserId == userId).ToListAsync(cancellationToken))
        {
            walk.UserId = null;
            publisher.WalkGone(walk.Id, userId, now);
        }
        foreach (ConversationRecord conversation in await db.Conversations.Where(conversation => conversation.UserId == userId).ToListAsync(cancellationToken))
        {
            publisher.ConversationGone(conversation.Id, userId, now);
            conversation.UserId = null;
            if (conversation.RetiredBy == userId)
                conversation.RetiredBy = null;
            await conversations.PublishAsync(conversation, now, cancellationToken);
        }
        foreach (LogRecord log in await db.Logs.Where(log => log.UserId == userId).ToListAsync(cancellationToken))
        {
            publisher.LogGone(log.Id, userId, now);
            log.UserId = null;
        }
        foreach (ClaimRecord claim in await db.Claims.Where(claim => claim.UserId == userId).ToListAsync(cancellationToken))
        {
            db.Claims.Remove(claim);
            publisher.ClaimGone(claim.Id, now);
        }
        await db.Names.Where(name => name.UserId == userId).ExecuteDeleteAsync(cancellationToken);
        await db.Batches.Where(batch => batch.EnteredBy == userId).ExecuteUpdateAsync(set => set.SetProperty(batch => batch.EnteredBy, (Guid?)null), cancellationToken);
        await db.Conversations.Where(conversation => conversation.RetiredBy == userId)
            .ExecuteUpdateAsync(set => set.SetProperty(conversation => conversation.RetiredBy, (Guid?)null), cancellationToken);
        await db.Skips.Where(skip => skip.UserId == userId).ExecuteUpdateAsync(set => set.SetProperty(skip => skip.UserId, (Guid?)null), cancellationToken);
        await db.Reports.Where(report => report.UserId == userId).ExecuteUpdateAsync(set => set.SetProperty(report => report.UserId, (Guid?)null), cancellationToken);
        await db.Reports.Where(report => report.ResolvedBy == userId).ExecuteUpdateAsync(set => set.SetProperty(report => report.ResolvedBy, (Guid?)null), cancellationToken);
        await db.Settings.Where(settings => settings.ChangedBy == userId).ExecuteUpdateAsync(set => set.SetProperty(settings => settings.ChangedBy, (Guid?)null), cancellationToken);
        await db.ExclusionZones.Where(zone => zone.ChangedBy == userId).ExecuteUpdateAsync(set => set.SetProperty(zone => zone.ChangedBy, (Guid?)null), cancellationToken);
        await db.ExclusionAddresses.Where(address => address.ChangedBy == userId)
            .ExecuteUpdateAsync(set => set.SetProperty(address => address.ChangedBy, (Guid?)null), cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
    }
}

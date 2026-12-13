using GSBC.ChurchApp.Features.Outreach.Api.Data;
using GSBC.ChurchApp.Features.Outreach.Contracts;
using GSBC.ChurchApp.Platform.Common;
using GSBC.ChurchApp.Platform.Data;
using Microsoft.EntityFrameworkCore;

namespace GSBC.ChurchApp.Features.Outreach.Api;

internal sealed class OutreachKeeping(
    OutreachDbContext db,
    OutreachPublisher publisher,
    OutreachSettingsStore settingsStore,
    OutreachMinistries ministries,
    OutreachNames names,
    OutreachGoals goals,
    OutreachTelling telling,
    TimeProvider time)
{
    private static readonly TimeSpan MarksArriveWithin = TimeSpan.FromHours(1);

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        DateTime now = time.GetUtcNow().UtcDateTime;
        OutreachSettings settings = await settingsStore.GetAsync(cancellationToken);
        await SettingsAsync(now, cancellationToken);
        List<CampaignRecord> endingSoon = await StagesAsync(now, cancellationToken);
        await CampaignsAsync(now, cancellationToken);
        await CoverageAsync(settings, now, cancellationToken);
        await RepairResentStreetsAsync(settings, now, cancellationToken);
        await DaysAsync(now, cancellationToken);
        await LapseAsync(now, cancellationToken);
        await PrayerAsync(settings, now, cancellationToken);
        await RetireFeedsAsync(now, cancellationToken);
        await names.KeepAsync(now, cancellationToken);
        await goals.KeepAsync(now, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        foreach (CampaignRecord campaign in endingSoon)
            await telling.EndingSoonAsync(campaign, cancellationToken);
    }

    private async Task<List<CampaignRecord>> StagesAsync(DateTime now, CancellationToken cancellationToken)
    {
        DateOnly today = ChurchTime.DayOf(now);
        List<CampaignRecord> endingSoon = [];
        foreach (CampaignRecord campaign in await db.Campaigns.Where(campaign => !campaign.General && campaign.Stage != CampaignStage.Finished).ToListAsync(cancellationToken))
        {
            CampaignStage next = CampaignStages.Advance(campaign.Stage, campaign.StageSetOn, campaign.StartsOn, campaign.EndsOn, campaign.WrapUpDays, today);
            if (next == campaign.Stage)
                continue;
            campaign.Stage = next;
            campaign.ChangedAt = now;
            if (CampaignTelling.ShouldTell(campaign))
            {
                campaign.ToldEndingAt = now;
                endingSoon.Add(campaign);
            }
            publisher.Campaign(campaign, now);
            await publisher.DeskAsync("campaign", campaign.Id, now, cancellationToken);
        }
        return endingSoon;
    }

    private async Task SettingsAsync(DateTime now, CancellationToken cancellationToken)
    {
        byte[]? latest = await LatestAsync(OutreachFeeds.Settings, OutreachPublisher.SettingsId, cancellationToken);
        List<string> running = (await ministries.RunningAsync(cancellationToken)).Select(ministry => ministry.Id.ToString()).ToList();
        if (latest is not { Length: > 0 } || !OutreachPayloads.Decode<OutreachSettings>(latest).MinistryIds.SequenceEqual(running))
            await settingsStore.PublishAsync(now, cancellationToken);
    }

    private async Task CampaignsAsync(DateTime now, CancellationToken cancellationToken)
    {
        List<string> published = await db.FeedChanges.AsNoTracking().Where(change => change.Feed == OutreachFeeds.Campaigns)
            .Select(change => change.RecordId).Distinct().ToListAsync(cancellationToken);
        foreach (CampaignRecord campaign in await db.Campaigns.ToListAsync(cancellationToken))
            if (!published.Contains(campaign.Id.ToString()) || (db.Entry(campaign).State == EntityState.Unchanged && await OutOfDateAsync(campaign, cancellationToken)))
                publisher.Campaign(campaign, now);
    }

    private async Task<bool> OutOfDateAsync(CampaignRecord campaign, CancellationToken cancellationToken) =>
        await LatestAsync(OutreachFeeds.Campaigns, campaign.Id.ToString(), cancellationToken) is { } latest
        && !latest.AsSpan().SequenceEqual(OutreachPayloads.Encode(OutreachViews.Campaign(campaign)));

    private async Task CoverageAsync(OutreachSettings settings, DateTime now, CancellationToken cancellationToken)
    {
        List<string> stale = await db.FeedChanges.AsNoTracking()
            .Where(change => change.Feed == OutreachFeeds.Coverage && !change.Deleted && change.EndsAt <= now
                             && !db.FeedChanges.Any(newer => newer.Feed == change.Feed && newer.RecordId == change.RecordId && newer.Cursor > change.Cursor))
            .Select(change => change.RecordId).ToListAsync(cancellationToken);
        foreach (IGrouping<Guid, (Guid Campaign, string Street)> campaign in stale.Select(Split).Where(key => key.Campaign != Guid.Empty).GroupBy(key => key.Campaign))
            await publisher.StreetsAsync(campaign.Key, campaign.Select(key => key.Street), settings, now, cancellationToken);
    }

    private async Task RepairResentStreetsAsync(OutreachSettings settings, DateTime now, CancellationToken cancellationToken)
    {
        foreach (WalkRecord walk in await db.Walks.Where(walk => walk.Doubtful == WalkCoverage.ResentStreetsMarkedDoubtful).ToListAsync(cancellationToken))
        {
            List<WalkPieceRecord> pieces = await db.WalkPieces.Where(piece => piece.WalkId == walk.Id).ToListAsync(cancellationToken);
            walk.Metres = pieces.Sum(piece => Math.Max(0, piece.Metres));
            walk.LetterboxingMetres = pieces.Where(piece => piece.Letterboxing).Sum(piece => Math.Max(0, piece.Metres));
            walk.DrivenMetres = pieces.Sum(piece => piece.DrivenMetres);

            List<CoverageRecord> coverage = await db.Coverage.Where(record => record.WalkId == walk.Id).ToListAsync(cancellationToken);
            List<CoverageRecord> repeats = WalkCoverage.Repeats(coverage);
            db.Coverage.RemoveRange(repeats);
            List<CoverageRecord> counted = coverage.Except(repeats).Where(record => record.CampaignId == walk.Campaigns[0]).ToList();
            DateTime marksUntil = walk.LastAt + MarksArriveWithin;
            List<SkipRecord> marks = await db.Skips.Where(skip => skip.Kind == SkipKind.NoJunkMail && skip.InstallId == walk.InstallId
                                                                && skip.At >= walk.StartedAt && skip.At <= marksUntil).ToListAsync(cancellationToken);
            walk.Letterboxes = Math.Max(0, counted.Sum(record => record.Letterboxes) - WalkCoverage.NotDelivered(counted, marks));
            walk.Doubtful = "";
            await db.SaveChangesAsync(cancellationToken);

            foreach (IGrouping<Guid, CoverageRecord> campaign in repeats.GroupBy(record => record.CampaignId))
                await publisher.StreetsAsync(campaign.Key, campaign.Select(record => record.Street), settings, now, cancellationToken);
            publisher.Walk(walk, true, now);
        }
    }

    private static (Guid Campaign, string Street) Split(string recordId)
    {
        int slash = recordId.IndexOf('/');
        return slash > 0 && Guid.TryParseExact(recordId[..slash], "N", out Guid campaign) ? (campaign, recordId[(slash + 1)..]) : (Guid.Empty, "");
    }

    private async Task DaysAsync(DateTime now, CancellationToken cancellationToken)
    {
        DateTime ahead = now + OutreachPublisher.DaysAhead;
        DateTime behind = now - OutreachPublisher.DaysKeptAfter;
        List<DayRecord> changing = await db.Days
            .Where(day => day.OnPhones != (day.Published && day.EndsAt > behind && day.StartsAt < ahead))
            .ToListAsync(cancellationToken);
        foreach (DayRecord day in changing)
            publisher.Day(day, await db.Routes.Where(route => route.DayId == day.Id).ToListAsync(cancellationToken), now);

        List<Guid> ended = await db.Days.Where(day => day.EndsAt <= now).Select(day => day.Id).ToListAsync(cancellationToken);
        foreach (ClaimRecord claim in await db.Claims.Where(claim => !claim.Ended && ended.Contains(claim.DayId)).ToListAsync(cancellationToken))
        {
            claim.Ended = true;
            publisher.ClaimGone(claim.Id, now);
        }
    }

    private async Task LapseAsync(DateTime now, CancellationToken cancellationToken)
    {
        foreach (SkipRecord skip in await db.Skips.Where(skip => skip.LapsedAt == null && skip.Until != null && skip.Until <= now).ToListAsync(cancellationToken))
        {
            skip.LapsedAt = now;
            publisher.SkipGone(skip.Id, now);
        }
    }

    private async Task PrayerAsync(OutreachSettings settings, DateTime now, CancellationToken cancellationToken)
    {
        HashSet<Guid> shown = (await LiveRowsAsync(OutreachFeeds.Prayer, "", cancellationToken))
            .Select(row => OutreachPublisher.PrayerConversation(row.RecordId)).OfType<Guid>().ToHashSet();
        List<ConversationRecord> points = await db.Conversations.AsNoTracking().Where(conversation => conversation.PrayerPoint != "").ToListAsync(cancellationToken);
        List<ConversationRecord> changed = points.Where(point => ConversationRules.OnPrayerList(point, now, settings.PrayerListMonths) != shown.Contains(point.Id)).ToList();
        IReadOnlyDictionary<Guid, string> known = await names.OfAsync(changed.Select(point => point.UserId), cancellationToken);
        foreach (ConversationRecord point in changed)
            await publisher.PrayerAsync(point,
                ConversationRules.OnPrayerList(point, now, settings.PrayerListMonths) ? OutreachViews.Prayer(point, OutreachNames.Short(point.UserId, known)) : null, now,
                cancellationToken);
        HashSet<Guid> kept = points.Select(point => point.Id).ToHashSet();
        foreach (Guid gone in shown.Where(id => !kept.Contains(id)))
            await publisher.PrayerAsync(new ConversationRecord { Id = gone }, null, now, cancellationToken);
    }

    private async Task RetireFeedsAsync(DateTime now, CancellationToken cancellationToken)
    {
        foreach (string feed in OutreachFeeds.Retired)
            foreach (FeedChangeRecord row in await LiveRowsAsync(feed, "", cancellationToken))
                publisher.Retire(row, now);
        foreach (FeedChangeRecord row in await LiveRowsAsync(OutreachFeeds.Mine, OutreachPublisher.CountingPrefix, cancellationToken))
            publisher.Retire(row, now);
    }

    private async Task<List<FeedChangeRecord>> LiveRowsAsync(string feed, string prefix, CancellationToken cancellationToken) =>
        await db.FeedChanges.AsNoTracking()
            .Where(change => change.Feed == feed && !change.Deleted && change.RecordId.StartsWith(prefix)
                             && !db.FeedChanges.Any(newer => newer.Feed == change.Feed && newer.RecordId == change.RecordId && newer.Cursor > change.Cursor))
            .ToListAsync(cancellationToken);

    private async Task<byte[]?> LatestAsync(string feed, string recordId, CancellationToken cancellationToken) =>
        await db.FeedChanges.AsNoTracking().Where(change => change.Feed == feed && change.RecordId == recordId)
            .OrderByDescending(change => change.Cursor).Select(change => change.Payload).FirstOrDefaultAsync(cancellationToken);
}

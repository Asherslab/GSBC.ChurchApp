using Grpc.Core;
using GSBC.ChurchApp.Features.Outreach.Api.Data;
using GSBC.ChurchApp.Features.Outreach.Contracts;
using GSBC.ChurchApp.Features.Outreach.Maps.Contracts;
using GSBC.ChurchApp.Platform.Common;
using Microsoft.EntityFrameworkCore;

namespace GSBC.ChurchApp.Features.Outreach.Api;

internal sealed class OutreachGoals(
    OutreachDbContext db,
    OutreachPublisher publisher,
    OutreachMinistries ministries,
    IRegionSquares squares,
    IGoalProgress progress,
    TimeProvider time)
{
    public async Task SaveGoalAsync(GoalSave save, CancellationToken cancellationToken)
    {
        await ministries.CheckAsync(save.MinistryId, cancellationToken);
        Goal asked = save.Goal;
        DateTime now = Now;
        DateOnly today = ChurchTime.DayOf(now);
        DateOnly? starts = OutreachRules.DateOf(asked.StartsOn);
        DateOnly? target = OutreachRules.DateOf(asked.TargetOn);
        if (GoalChecks.WhyNot(asked, starts ?? today, target) is { } why)
            throw Invalid(why);
        Guid? campaign = null;
        if (asked.Campaign.Length > 0)
            campaign = Guid.TryParse(asked.Campaign, out Guid chosen) && await db.Campaigns.AnyAsync(found => found.Id == chosen, cancellationToken)
                ? chosen
                : throw Invalid("Choose a campaign, or any campaign.");

        Guid id = Guid.TryParse(asked.Id, out Guid given) && given != Guid.Empty ? given : Guid.CreateVersion7();
        GoalRecord? goal = await db.Goals.FirstOrDefaultAsync(found => found.Id == id, cancellationToken);
        if (goal is null)
        {
            goal = new GoalRecord { Id = id, CreatedAt = now };
            db.Goals.Add(goal);
        }
        bool measureChanged = goal.CampaignId != campaign || goal.Counts != asked.Counts || goal.Target != asked.Target || goal.StartsOn != (starts ?? goal.StartsOn)
                              || !goal.AreaLats.SequenceEqual(asked.Area.Select(point => point.Lat)) || !goal.AreaLngs.SequenceEqual(asked.Area.Select(point => point.Lng));
        goal.Name = OutreachRules.Clip(asked.Name, OutreachRules.LongestName);
        goal.CampaignId = campaign;
        goal.AreaLats = [.. asked.Area.Select(point => point.Lat)];
        goal.AreaLngs = [.. asked.Area.Select(point => point.Lng)];
        goal.Regions = AreaRules.SquaresTouched(asked.Area, await squares.BuiltAsync(cancellationToken));
        goal.Counts = asked.Counts;
        goal.Target = goal.Counts == GoalCounts.Nothing ? 0 : asked.Target;
        goal.StartsOn = starts ?? (goal.CreatedAt == now ? today : goal.StartsOn);
        goal.TargetOn = target;
        if (measureChanged)
            goal.ReachedOn = null;
        goal.ChangedAt = now;
        await WorkOutAsync(goal, today, now, cancellationToken);
        publisher.Goal(goal, now);
        await publisher.DeskAsync("goal", id, now, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteGoalAsync(ThingRef thing, CancellationToken cancellationToken)
    {
        await ministries.CheckAsync(thing.MinistryId, cancellationToken);
        if (!Guid.TryParse(thing.Id, out Guid id) || await db.Goals.FirstOrDefaultAsync(found => found.Id == id, cancellationToken) is not { } goal)
            return;
        DateTime now = Now;
        db.Goals.Remove(goal);
        publisher.GoalGone(id, now);
        await publisher.DeskAsync("goal", id, now, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task SaveBoundaryAsync(BoundarySave save, CancellationToken cancellationToken)
    {
        await ministries.CheckAsync(save.MinistryId, cancellationToken);
        string name = OutreachRules.Clip(save.Boundary.Name, OutreachRules.LongestName);
        if (name.Length == 0)
            throw Invalid("Give the line a name.");
        if (save.Boundary.Points.Count is < 2 or > 2000 || !save.Boundary.Points.All(point => point.Lat is >= -90 and <= 90 && point.Lng is >= -180 and <= 180))
            throw Invalid("Draw the line with at least two points.");
        DateTime now = Now;
        Guid id = Guid.TryParse(save.Boundary.Id, out Guid given) && given != Guid.Empty ? given : Guid.CreateVersion7();
        BoundaryRecord? boundary = await db.Boundaries.FirstOrDefaultAsync(found => found.Id == id, cancellationToken);
        if (boundary is null)
        {
            boundary = new BoundaryRecord { Id = id };
            db.Boundaries.Add(boundary);
        }
        boundary.Name = name;
        boundary.Lats = [.. save.Boundary.Points.Select(point => point.Lat)];
        boundary.Lngs = [.. save.Boundary.Points.Select(point => point.Lng)];
        boundary.ChangedAt = now;
        await publisher.DeskAsync("boundary", id, now, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteBoundaryAsync(ThingRef thing, CancellationToken cancellationToken)
    {
        await ministries.CheckAsync(thing.MinistryId, cancellationToken);
        if (!Guid.TryParse(thing.Id, out Guid id) || await db.Boundaries.FirstOrDefaultAsync(found => found.Id == id, cancellationToken) is not { } boundary)
            return;
        db.Boundaries.Remove(boundary);
        await publisher.DeskAsync("boundary", id, Now, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task KeepAsync(DateTime now, CancellationToken cancellationToken)
    {
        DateOnly today = ChurchTime.DayOf(now);
        List<string> live = await LiveAsync(cancellationToken);
        foreach (GoalRecord goal in await db.Goals.ToListAsync(cancellationToken))
        {
            bool shown = GoalRules.Shown(goal, today);
            if (shown)
            {
                byte[] before = OutreachPayloads.Encode(Comparable(goal));
                await WorkOutAsync(goal, today, now, cancellationToken);
                if (!live.Contains(goal.Id.ToString()) || !before.AsSpan().SequenceEqual(OutreachPayloads.Encode(Comparable(goal))))
                    publisher.Goal(goal, now);
            }
            else if (live.Contains(goal.Id.ToString()))
                publisher.GoalGone(goal.Id, now);
        }
    }

    private static Goal Comparable(GoalRecord goal)
    {
        Goal view = OutreachViews.Goal(goal);
        if (view.Standing is { } standing)
            standing.WorkedOutAt = default;
        return view;
    }

    private async Task WorkOutAsync(GoalRecord goal, DateOnly today, DateTime now, CancellationToken cancellationToken)
    {
        DateTime since = ChurchTime.ToUtc(goal.StartsOn.ToDateTime(TimeOnly.MinValue));
        AreaDone? area = goal.AreaLats.Count > 0 ? await progress.AreaAsync(goal, since, cancellationToken) : null;
        GoalRules.WorkOut(goal, area, await CountedAsync(goal, since, cancellationToken), today, now);
    }

    private async Task<int> CountedAsync(GoalRecord goal, DateTime since, CancellationToken cancellationToken)
    {
        if (goal.Counts == GoalCounts.Nothing)
            return 0;
        Guid? campaign = goal.CampaignId;
        IQueryable<WalkRecord> walks = db.Walks.AsNoTracking()
            .Where(walk => walk.StartedAt >= since && walk.Doubtful == "" && (campaign == null || walk.Campaigns.Contains(campaign.Value)));
        return goal.Counts switch
        {
            GoalCounts.Letterboxes => await walks.SumAsync(walk => walk.Letterboxes, cancellationToken),
            GoalCounts.Tracts => await walks.SumAsync(walk => walk.Letterboxes + walk.Tracts, cancellationToken)
                                 + await db.Logs.AsNoTracking().Where(log => log.On >= goal.StartsOn && (campaign == null || log.CampaignId == campaign))
                                     .SumAsync(log => log.Tracts, cancellationToken),
            GoalCounts.Conversations => await walks.SumAsync(walk => walk.Conversations, cancellationToken)
                                        + await db.Conversations.AsNoTracking()
                                            .CountAsync(conversation => conversation.WalkId == null && conversation.At >= since
                                                                        && (campaign == null || conversation.CampaignId == campaign), cancellationToken),
            _ => 0,
        };
    }

    private async Task<List<string>> LiveAsync(CancellationToken cancellationToken) =>
        await db.FeedChanges.AsNoTracking()
            .Where(change => change.Feed == OutreachFeeds.Goals && !change.Deleted
                             && !db.FeedChanges.Any(newer => newer.Feed == change.Feed && newer.RecordId == change.RecordId && newer.Cursor > change.Cursor))
            .Select(change => change.RecordId).ToListAsync(cancellationToken);

    private DateTime Now => time.GetUtcNow().UtcDateTime;

    private static RpcException Invalid(string message) => new(new Status(StatusCode.InvalidArgument, message));
}

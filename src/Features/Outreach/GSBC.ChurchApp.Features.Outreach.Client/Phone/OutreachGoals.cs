using GSBC.ChurchApp.Features.Outreach.Contracts;
using GSBC.ChurchApp.Platform.Client.Feeds;
using GSBC.ChurchApp.Platform.Common;

namespace GSBC.ChurchApp.Features.Outreach.Client.Phone;

public sealed class OutreachGoals(ILocalFeeds feeds)
{
    public static readonly IReadOnlyList<string> Feeds = [OutreachFeeds.Goals];

    private const int Page = 200;

    public async Task<IReadOnlyList<Goal>> LoadAsync()
    {
        if (!feeds.IsAvailable)
            return [];
        List<Goal> goals = [];
        for (int offset = 0; ; offset += Page)
        {
            IReadOnlyList<StoredRecord> page = await feeds.ReadPageAsync(new FeedPageQuery(OutreachFeeds.Goals, Limit: Page, Offset: offset));
            foreach (StoredRecord record in page)
            {
                using MemoryStream stream = new(record.Payload);
                goals.Add(OutreachContractsModel.Instance.Deserialize<Goal>(stream));
            }
            if (page.Count < Page)
                return goals;
        }
    }
}

public sealed record GoalsShown(Goal? Featured, IReadOnlyList<Goal> Others)
{
    public static GoalsShown None { get; } = new(null, []);

    public IEnumerable<Goal> All => Featured is null ? Others : [Featured, .. Others];
}

public static class GoalChoice
{
    public const int ShownAfterReachedDays = 14;

    public static bool Shown(Goal goal, DateOnly today) =>
        (OutreachRules.DateOf(goal.StartsOn) is not { } starts || starts <= today)
        && (OutreachRules.DateOf(goal.Standing?.ReachedOn) is not { } reached || reached.AddDays(ShownAfterReachedDays) >= today);

    public static bool Reached(Goal goal) => OutreachRules.DateOf(goal.Standing?.ReachedOn) is not null;

    public static bool HasArea(Goal goal) => OutreachRules.IsAPolygon(goal.Area);

    public static GoalsShown For(IReadOnlyList<Goal> goals, IReadOnlyList<string> carried, GeoPoint? here, DateOnly today)
    {
        HashSet<string> carrying = [.. carried];
        List<Goal> ranked =
        [
            .. goals.Where(goal => Shown(goal, today))
                .OrderBy(goal => Reached(goal))
                .ThenBy(goal => goal.Campaign.Length == 0 || carrying.Contains(goal.Campaign) ? 0 : 1)
                .ThenBy(goal => here is { } point && HasArea(goal) ? OutreachRules.Contains(goal.Area, point) ? 0 : 1 : 2)
                .ThenBy(goal => here is { } point && HasArea(goal) ? Distance(goal.Area, point) : double.MaxValue)
                .ThenBy(goal => OutreachRules.DateOf(goal.TargetOn) ?? DateOnly.MaxValue)
                .ThenBy(goal => goal.Name, StringComparer.CurrentCultureIgnoreCase),
        ];
        return ranked.Count == 0 ? GoalsShown.None : new GoalsShown(ranked[0], ranked[1..]);
    }

    private static double Distance(IReadOnlyList<GeoPoint> area, GeoPoint point)
    {
        double lat = area.Average(corner => corner.Lat);
        double lng = area.Average(corner => corner.Lng);
        double across = (lng - point.Lng) * Math.Cos(point.Lat * Math.PI / 180);
        return Math.Sqrt((lat - point.Lat) * (lat - point.Lat) + across * across);
    }
}

public sealed record GoalsForYouView(GoalsShown Goals, OutreachNow Now)
{
    public string CampaignOf(Goal goal) => GoalWords.Campaign(goal, Now);
}

public sealed class GoalsForYou(OutreachStore store, OutreachGoals goals, WhereYouAre where, WalkChoices choices, TimeProvider time)
{
    public static readonly IReadOnlyList<string> Feeds = [.. OutreachStore.Feeds, .. OutreachGoals.Feeds];

    public async Task<GoalsForYouView> LoadAsync()
    {
        OutreachNow now = await store.LoadAsync();
        DateOnly today = ChurchTime.Today(time);
        IReadOnlyList<string> carried = WalkPlanning.Carried(now, await choices.CarryingAsync(), today);
        Here here = await where.FindAsync(mayAsk: false);
        return new GoalsForYouView(GoalChoice.For(await goals.LoadAsync(), carried, here.Point is { } point ? EngineInputs.Point(point) : null, today), now);
    }
}

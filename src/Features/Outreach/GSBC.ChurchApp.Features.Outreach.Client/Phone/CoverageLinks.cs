using GSBC.ChurchApp.Features.Outreach.Maps.Contracts;
using GSBC.ChurchApp.Features.Outreach.Contracts;
using GSBC.ChurchApp.Platform.Client.Feeds;
using GSBC.ChurchApp.Platform.Ui.Maps;

namespace GSBC.ChurchApp.Features.Outreach.Client.Phone;

public static class CoverageLinks
{
    public const string Done = "outreach/done";

    public const string FromOutreach = "outreach";

    public static string Goal(string goalId, bool fromOutreach = false) =>
        $"outreach/done?goal={Uri.EscapeDataString(goalId)}{(fromOutreach ? $"&from={FromOutreach}" : "")}";

    public static string Showing(IEnumerable<string> campaigns) => $"outreach/done?campaigns={Uri.EscapeDataString(string.Join(',', campaigns))}";

    public static IReadOnlyList<string>? Campaigns(string? asked) =>
        string.IsNullOrEmpty(asked) ? null : asked.Split(',', StringSplitOptions.RemoveEmptyEntries);

    public static string WalkIn(Goal goal, MapPoint? here)
    {
        if (!GoalChoice.HasArea(goal))
            return OutreachLinks.PlanWalk;
        if (here is { } you && OutreachRules.Contains(goal.Area, new GeoPoint { Lat = you.Lat, Lng = you.Lon }))
            return OutreachLinks.PlanWalk;
        FormattableString start = $"{OutreachLinks.PlanWalk}?lat={goal.Area.Average(point => point.Lat)}&lon={goal.Area.Average(point => point.Lng)}";
        return FormattableString.Invariant(start);
    }

    public static readonly IReadOnlyList<string> Feeds = [OutreachMapsFeeds.Regions];

    public static async Task<bool> AnyMapsAsync(ILocalFeeds feeds) =>
        feeds.IsAvailable && (await feeds.ReadPageAsync(new FeedPageQuery(OutreachMapsFeeds.Regions, Limit: 1, Offset: 0))).Count > 0;
}

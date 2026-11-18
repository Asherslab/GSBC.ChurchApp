using GSBC.ChurchApp.Features.Outreach.Maps.Contracts;
using GSBC.ChurchApp.Platform.Client.Feeds;

namespace GSBC.ChurchApp.Features.Outreach.Client.Phone;

public static class CoverageLinks
{
    public const string Done = "outreach/done";

    public static string Goal(string goalId) => $"outreach/done?goal={Uri.EscapeDataString(goalId)}";

    public static readonly IReadOnlyList<string> Feeds = [OutreachMapsFeeds.Regions];

    public static async Task<bool> AnyMapsAsync(ILocalFeeds feeds) =>
        feeds.IsAvailable && (await feeds.ReadPageAsync(new FeedPageQuery(OutreachMapsFeeds.Regions, Limit: 1, Offset: 0))).Count > 0;
}

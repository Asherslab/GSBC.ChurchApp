using GSBC.ChurchApp.Features.Outreach.Contracts;
using GSBC.ChurchApp.Features.Outreach.Maps.Contracts;
using GSBC.ChurchApp.Features.Outreach.Routing;
using GSBC.ChurchApp.Platform.Client.Feeds;
using GSBC.ChurchApp.Platform.Common;
using GSBC.ChurchApp.Platform.Ui.Maps;
using RoutingPoint = GSBC.ChurchApp.Features.Outreach.Routing.GeoPoint;
using MapArea = GSBC.ChurchApp.Platform.Ui.Maps.MapArea;

namespace GSBC.ChurchApp.Features.Outreach.Client.Phone;

public enum CoverageState
{
    Ready,
    NoMapsYet,
    GettingTheMap,
}

public sealed record CoverageRequest(IReadOnlyList<string>? Campaigns, string? Goal);

public sealed record AreaMap(MapSource Source, IReadOnlyList<MapLine> Lines, IReadOnlyList<MapArea> Areas, MapFrame Frame);

public sealed record AroundMap(OutreachRegion Region, MapSource Source, CoverageMap Coverage, MapFrame Frame);

public sealed record CoverageScreenView(
    CoverageState State,
    OutreachNow Now,
    IReadOnlyList<Campaign> Choices,
    IReadOnlyList<string> Shown,
    GoalsShown Goals,
    Goal? Goal,
    IReadOnlyDictionary<string, AreaMap> GoalMaps,
    AroundMap? Around,
    MapYou? You,
    bool Offline)
{
    public AreaMap? Focus => Goal is { } goal ? GoalMaps.GetValueOrDefault(goal.Id) : null;
}

public sealed class CoverageScreen(OutreachStore store, OutreachGoals goals, WhereYouAre where, RegionMaps regions, WalkChoices choices, ILocalFeeds feeds, TimeProvider time)
{
    public static readonly IReadOnlyList<string> Feeds = [.. OutreachStore.Feeds, .. OutreachGoals.Feeds];

    private const int FramePadding = 24;

    public async Task<CoverageScreenView> LoadAsync(CoverageRequest request)
    {
        OutreachNow now = await store.LoadAsync();
        DateOnly today = ChurchTime.Today(time);
        IReadOnlyList<string> carried = WalkPlanning.Carried(now, await choices.CarryingAsync(), today);
        List<Campaign> choosable = [.. now.Campaigns.Where(campaign => OutreachRules.IsActive(campaign, today)).OrderBy(campaign => campaign.General).ThenBy(campaign => campaign.Name)];
        IReadOnlyList<string> shown = Shown(request.Campaigns, carried, choosable);
        Here here = await where.FindAsync(mayAsk: false);
        RoutingPoint? point = here.Point;
        GoalsShown goalsShown = GoalChoice.For(await goals.LoadAsync(), carried, point is { } p ? EngineInputs.Point(p) : null, today);
        Goal? goal = request.Goal is { } id ? goalsShown.All.FirstOrDefault(candidate => candidate.Id == id) : null;
        MapYou? you = point is { } at ? new MapYou(new MapPoint(at.Lat, at.Lon), here.Accuracy) : null;
        bool offline = feeds.State == SyncState.Offline;
        OutreachMarks marks = EngineInputs.Marks(now.Skips, now.Exclusions);
        Dictionary<string, CoverageMap> built = [];

        async Task<(RegionOnPhone Kept, StreetGraph? Graph)?> Region(OutreachRegion? region, bool keep)
        {
            if (region is null)
                return null;
            RegionOnPhone kept = await regions.OnPhoneAsync(region);
            if (!kept.Kept && !keep)
                return null;
            if (!kept.Kept)
            {
                await regions.KeepAsync(region, false);
                kept = await regions.OnPhoneAsync(region);
            }
            return (kept, await regions.GraphAsync(region));
        }

        CoverageMap Built(OutreachRegion region, StreetGraph graph) =>
            built.TryGetValue(region.Id, out CoverageMap? map) ? map : built[region.Id] = PhoneCoverage.Build(graph, now.Coverage, shown, marks, now.Settings.RestDays, today);

        Dictionary<string, AreaMap> goalMaps = [];
        foreach (Goal each in goalsShown.All.Where(GoalChoice.HasArea).Where(each => each == goal || Showing(each, shown)))
        {
            bool focused = each == goal;
            if (await Region(RegionFor(now, each, point, shown), keep: focused) is not ({ } kept, { } graph))
                continue;
            if (PhoneCoverage.ForGoal(graph, each, now.Coverage, marks, now.Settings.RestDays, today) is not { } streets)
                continue;
            IReadOnlyList<MapLine> lines = focused ? [.. streets.Done, .. streets.ToDo] : streets.Done;
            goalMaps[each.Id] = new AreaMap(regions.SourceFor(kept), lines, [streets.Area], streets.Frame);
        }

        if (goal is not null)
        {
            CoverageState focusState = goalMaps.ContainsKey(goal.Id) || !GoalChoice.HasArea(goal) ? CoverageState.Ready : CoverageState.GettingTheMap;
            return new CoverageScreenView(focusState, now, choosable, shown, goalsShown, goal, goalMaps, null, you, offline);
        }

        if (await Region(RegionFor(now, null, point, shown), keep: true) is not ({ } around, var aroundGraph))
            return new CoverageScreenView(CoverageState.NoMapsYet, now, choosable, shown, goalsShown, null, goalMaps, null, you, offline);
        if (aroundGraph is null)
            return new CoverageScreenView(CoverageState.GettingTheMap, now, choosable, shown, goalsShown, null, goalMaps, null, you, offline);
        OutreachRegion region = around.Region;
        MapFrame frame = point is { } centre && RegionMaps.Bounds(region.Bounds).Contains(centre)
            ? MapFrame.Around([new MapPoint(centre.Lat - Near, centre.Lon - Near), new MapPoint(centre.Lat + Near, centre.Lon + Near)], FramePadding)
            : Whole(region);
        AroundMap aroundMap = new(region, regions.SourceFor(around), Built(region, aroundGraph), frame);
        return new CoverageScreenView(CoverageState.Ready, now, choosable, shown, goalsShown, null, goalMaps, aroundMap, you, offline);
    }

    public static bool Showing(Goal goal, IReadOnlyList<string> shown) => goal.Campaign.Length == 0 || shown.Contains(goal.Campaign);

    public static IReadOnlyList<string> Shown(IReadOnlyList<string>? asked, IReadOnlyList<string> carried, IReadOnlyList<Campaign> choosable)
    {
        HashSet<string> known = [.. choosable.Select(campaign => campaign.Id)];
        List<string> chosen = [.. (asked ?? carried).Where(known.Contains)];
        return chosen.Count > 0 ? chosen : [.. carried.Where(known.Contains).DefaultIfEmpty(choosable.FirstOrDefault()?.Id ?? "").Where(id => id.Length > 0)];
    }

    public static OutreachRegion? RegionFor(OutreachNow now, Goal? goal, RoutingPoint? here, IReadOnlyList<string> shown)
    {
        if (goal is not null && GoalChoice.HasArea(goal))
        {
            RoutingPoint middle = new(goal.Area.Average(corner => corner.Lat), goal.Area.Average(corner => corner.Lng));
            return RegionMaps.RegionAt(now.Regions, middle) ?? now.Regions.FirstOrDefault(region => goal.Regions.Contains(region.Id));
        }
        if (here is { } point && RegionMaps.RegionAt(now.Regions, point) is { } around)
            return around;
        return shown.Select(now.CampaignOf).OfType<Campaign>().SelectMany(campaign => campaign.Regions)
                   .Select(id => now.Regions.FirstOrDefault(region => region.Id == id)).OfType<OutreachRegion>().FirstOrDefault()
               ?? (here is { } far ? RegionMaps.Nearest(now.Regions, far) : now.Regions.FirstOrDefault());
    }

    private const double Near = 0.006;

    private static MapFrame Whole(OutreachRegion region) =>
        new(region.Core.South, region.Core.West, region.Core.North, region.Core.East, FramePadding);
}

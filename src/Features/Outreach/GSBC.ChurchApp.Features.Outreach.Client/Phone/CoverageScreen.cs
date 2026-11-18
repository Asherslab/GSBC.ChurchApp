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

public sealed record CoverageScreenView(
    CoverageState State,
    OutreachNow Now,
    IReadOnlyList<Campaign> Choices,
    IReadOnlyList<string> Shown,
    GoalsShown Goals,
    Goal? Goal,
    RegionOnPhone? Region,
    MapSource? Source,
    CoverageMap? Map,
    GoalStreets? GoalStreets,
    MapYou? You,
    MapFrame? Frame,
    bool Offline)
{
    public IReadOnlyList<MapLine> Lines => [.. Map?.Lines ?? [], .. GoalStreets?.ToDo ?? []];

    public IReadOnlyList<MapArea> Areas =>
        Goal is not null ? GoalStreets is { } streets ? [streets.Area] : []
        : [.. Goals.All.Where(GoalChoice.HasArea).Select(goal => new MapArea([.. goal.Area.Select(point => new MapPoint(point.Lat, point.Lng))], Dashed: true, Outline: true, Id: goal.Id))];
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
        CoverageScreenView Bare(CoverageState state, RegionOnPhone? onPhone = null, MapSource? source = null) =>
            new(state, now, choosable, shown, goalsShown, goal, onPhone, source, null, null, you, null, offline);

        if (RegionFor(now, goal, point, shown) is not { } region)
            return Bare(CoverageState.NoMapsYet);
        RegionOnPhone kept = await regions.OnPhoneAsync(region);
        if (!kept.Kept)
        {
            await regions.KeepAsync(region, false);
            kept = await regions.OnPhoneAsync(region);
        }
        MapSource mapSource = regions.SourceFor(kept);
        if (await regions.GraphAsync(region) is not { } graph)
            return Bare(CoverageState.GettingTheMap, kept, mapSource);

        OutreachMarks marks = EngineInputs.Marks(now.Skips, now.Exclusions);
        CoverageMap map = PhoneCoverage.Build(graph, now.Coverage, shown, marks, now.Settings.RestDays, today);
        GoalStreets? goalStreets = goal is null ? null : PhoneCoverage.ForGoal(graph, goal, now.Coverage, marks, today);
        MapFrame frame = goalStreets?.Frame ?? (point is { } centre && RegionMaps.Bounds(region.Bounds).Contains(centre)
            ? MapFrame.Around([new MapPoint(centre.Lat - Near, centre.Lon - Near), new MapPoint(centre.Lat + Near, centre.Lon + Near)], FramePadding)
            : Whole(region));
        return new CoverageScreenView(CoverageState.Ready, now, choosable, shown, goalsShown, goal, kept, mapSource, map, goalStreets, you, frame, offline);
    }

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
            RoutingPoint middle = new(goal.Area.Average(point => point.Lat), goal.Area.Average(point => point.Lng));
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

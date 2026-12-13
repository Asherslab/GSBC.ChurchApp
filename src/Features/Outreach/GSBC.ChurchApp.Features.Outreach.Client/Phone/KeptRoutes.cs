using System.Text.Json;
using GSBC.ChurchApp.Features.Outreach.Contracts;
using GSBC.ChurchApp.Features.Outreach.Maps.Contracts;
using GSBC.ChurchApp.Features.Outreach.Routing;
using GSBC.ChurchApp.Platform.Client.Preferences;
using GSBC.ChurchApp.Platform.Common;
using GSBC.ChurchApp.Platform.Ui.Maps;

namespace GSBC.ChurchApp.Features.Outreach.Client.Phone;

public sealed class KeptSide
{
    public string Street { get; set; } = "";
    public int Side { get; set; }
    public int From { get; set; }
    public int To { get; set; }

    public Contracts.Stretch ToStretch() => new() { Street = Street, Side = (StreetSide)Side, From = From, To = To };
}

public sealed class KeptRoute
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public List<string> Campaigns { get; set; } = [];
    public WalkMode Mode { get; set; }
    public string RegionId { get; set; } = "";
    public List<KeptSide> Sides { get; set; } = [];
    public double StopLat { get; set; }
    public double StopLon { get; set; }
    public DateTime WalkedAt { get; set; }
    public DateTime Until { get; set; }
    public int Letterboxes { get; set; }
}

public enum RestState
{
    Ready,
    Gone,
    GettingTheMap,
    NothingLeft,
}

public sealed record RestView(
    RestState State,
    KeptRoute? Kept,
    OutreachRegion? Region = null,
    MapSource? Source = null,
    RestToWalk? Walk = null,
    IReadOnlyList<MapLine>? Lines = null,
    IReadOnlyList<MapMarker>? Markers = null,
    MapFrame? Frame = null,
    WalkState? Walking = null,
    bool InPairs = false,
    int BundleSize = 50)
{
    public string StartsOn => Walk?.Summary.Steps.FirstOrDefault(step => step.Delivers)?.Street ?? "";
}

public sealed class KeptRoutes(ILocalPreferences preferences, OutreachStore store, RegionMaps regions, WalkSession walk, TimeProvider time)
{
    public static readonly IReadOnlyList<string> Feeds = OutreachStore.Feeds;
    public static readonly TimeSpan KeptFor = TimeSpan.FromDays(7);
    private const string Key = "outreach.kept-routes";

    public async Task<IReadOnlyList<KeptRoute>> ListAsync()
    {
        List<KeptRoute> all = await ReadAsync();
        DateTime now = time.GetUtcNow().UtcDateTime;
        List<KeptRoute> waiting = [.. all.Where(route => route.Until > now).OrderByDescending(route => route.WalkedAt)];
        if (waiting.Count != all.Count)
            await WriteAsync(waiting);
        return waiting;
    }

    public async Task SettleAsync(string resumed, KeptRoute? rest)
    {
        List<KeptRoute> all = [.. (await ListAsync()).Where(route => route.Id != resumed)];
        if (rest is not null)
            all.Insert(0, rest);
        await WriteAsync(all);
    }

    public async Task ForgetAsync(string id) => await WriteAsync([.. (await ListAsync()).Where(route => route.Id != id)]);

    public async Task<RestView> RestAsync(string id)
    {
        WalkState? walking = await walk.LoadAsync();
        if ((await ListAsync()).FirstOrDefault(route => route.Id == id) is not { } kept)
            return new RestView(RestState.Gone, null, Walking: walking);
        OutreachNow now = await store.LoadAsync();
        if (now.Regions.FirstOrDefault(region => region.Id == kept.RegionId) is not { } region)
            return new RestView(RestState.Gone, kept, Walking: walking);
        RegionOnPhone onPhone = await regions.OnPhoneAsync(region);
        if (!onPhone.Kept)
        {
            await regions.KeepAsync(region, false);
            onPhone = await regions.OnPhoneAsync(region);
        }
        MapSource source = regions.SourceFor(onPhone);
        if (await regions.GraphAsync(region) is not { } graph)
            return new RestView(RestState.GettingTheMap, kept, region, source, Walking: walking);
        bool inPairs = kept.Mode == WalkMode.Doorknock && now.Settings.DoorknockInPairs;
        int bundleSize = CampaignStages.BundleSizeOf(kept.Campaigns.Count > 0 ? now.CampaignOf(kept.Campaigns[0]) : null, now.Settings);
        if (WalkPlanning.Rest(WithWalked(now, kept), graph, kept, ChurchTime.Today(time)) is not { } rest)
            return new RestView(RestState.NothingLeft, kept, region, source, Walking: walking);
        List<MapLine> lines = [.. OutreachNearby.WalkedLines(now, graph, kept.Campaigns), .. WalkPlans.RouteLines(rest.Summary, null)];
        List<MapMarker> markers = [new(WalkPlans.Point(rest.Summary.Line[0]), MapMarkerKind.Start, "The rest starts here"), .. WalkPlans.Markers(rest.Summary)];
        MapFrame frame = MapFrame.Around(rest.Summary.Line.Select(WalkPlans.Point), 36);
        return new RestView(RestState.Ready, kept, region, source, rest, lines, markers, frame, walking, inPairs, bundleSize);
    }

    public static OutreachNow WithWalked(OutreachNow now, KeptRoute kept)
    {
        List<StreetCoverage> walked = [];
        foreach (IGrouping<string, KeptSide> street in kept.Sides.GroupBy(side => side.Street))
        {
            List<Contracts.CoveredStretch> done = [];
            foreach (StreetSide side in (StreetSide[])[StreetSide.Left, StreetSide.Right])
            {
                int at = 0;
                foreach (KeptSide left in street.Where(each => each.Side == (int)side).OrderBy(each => each.From))
                {
                    if (left.From > at)
                        done.Add(new Contracts.CoveredStretch { Side = side, From = at, To = left.From, At = kept.WalkedAt });
                    at = Math.Max(at, left.To);
                }
                if (at < OutreachRules.WholeStreet)
                    done.Add(new Contracts.CoveredStretch { Side = side, From = at, To = OutreachRules.WholeStreet, At = kept.WalkedAt });
            }
            walked.AddRange(kept.Campaigns.Select(campaign => new StreetCoverage { Campaign = campaign, Region = kept.RegionId, Street = street.Key, Stretches = done }));
        }
        return now with { Coverage = [.. now.Coverage, .. walked] };
    }

    public static WalkStart StartOf(RestView view) =>
        new(view.Kept!.Name, view.Kept.Campaigns, view.Kept.Mode, view.Region!, view.Walk!.Summary, Resumes: view.Kept.Id);

    private async Task<List<KeptRoute>> ReadAsync()
    {
        string? json = await preferences.GetAsync(Key);
        return string.IsNullOrEmpty(json) ? [] : JsonSerializer.Deserialize(json, WalkJson.Default.ListKeptRoute) ?? [];
    }

    private Task WriteAsync(List<KeptRoute> routes) =>
        preferences.SetAsync(Key, routes.Count == 0 ? null : JsonSerializer.Serialize(routes, WalkJson.Default.ListKeptRoute)).AsTask();
}

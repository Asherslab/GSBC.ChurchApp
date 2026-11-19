using GSBC.ChurchApp.Features.Outreach.Client.Phone;
using GSBC.ChurchApp.Features.Outreach.Contracts;
using GSBC.ChurchApp.Features.Outreach.Maps.Contracts;
using GSBC.ChurchApp.Features.Outreach.Routing;
using GSBC.ChurchApp.Features.Outreach.Routing.Tests;

namespace GSBC.ChurchApp.Features.Outreach.Client.Tests;

public sealed class JustWalkTests
{
    private static readonly string General = OutreachCampaigns.GeneralId.ToString();
    private static readonly TrackStyle Driving = new(1, 4, 2, KerbMetres: 0, MetresPerSecond: 14);

    [Fact]
    public async Task WithLetterboxingOffNothingIsMarkedAndTheDistanceStillCounts()
    {
        Phone phone = new();
        (WalkPlanner planner, WalkPlan plan) = await AnHourFromChurchAsync(phone);
        List<Arc>[] halves = Halves(plan.Arcs);
        List<GpsFix> commute = Tracks.Walk(planner.Network, halves[0], TrackStyle.InHand);
        List<GpsFix> letterboxing = Tracks.Walk(planner.Network, halves[1], TrackStyle.InHand).After(commute[^1]);
        await phone.Walk.StartAsync(WalkStart.JustWalk([General], await RegionAsync(phone), letterboxing: false));

        await WalkAsync(phone, commute);
        int sentWhileOff = phone.Outbox.Pieces().Sum(piece => piece.Metres);
        await phone.Actions.LetterboxingAsync(true);
        await WalkAsync(phone, letterboxing);
        await phone.Walk.FinishAsync();
        await phone.Walk.SaveAsync(phone.Walk.Seen().Select(seen => seen.Index).ToHashSet());

        List<WalkPiece> pieces = phone.Outbox.Pieces();
        Assert.All(pieces, piece => Assert.True(piece.Freeform));
        Assert.All(pieces.Where(piece => piece.Covered.Count > 0), piece => Assert.True(piece.Letterboxing));
        int offMetres = pieces.Where(piece => piece.Letterboxing == false).Sum(piece => piece.Metres);
        Assert.True(offMetres >= sentWhileOff && offMetres > 0, "the distance walked before the switch is sent as walked without letterboxing");
        HashSet<int> marked = Homes(planner.Network.Graph, pieces.SelectMany(piece => piece.Covered));
        HashSet<int> onlyLetterboxing = Tracks.Homes(planner.Network.Graph, Follow(planner, letterboxing).Covered);
        Assert.True(marked.Count(home => !onlyLetterboxing.Contains(home)) <= marked.Count * 0.05,
            "streets walked with letterboxing off aren't marked done");
        Assert.True(onlyLetterboxing.Count(marked.Contains) >= onlyLetterboxing.Count * 0.95);
    }

    [Fact]
    public async Task TheEndOfAJustWalkTakesBackAStreetTheWalkerUnticked()
    {
        Phone phone = new();
        (WalkPlanner planner, WalkPlan plan) = await AnHourFromChurchAsync(phone);
        await phone.Walk.StartAsync(WalkStart.JustWalk([General], await RegionAsync(phone), letterboxing: true));
        await WalkAsync(phone, Tracks.Walk(planner.Network, plan.Arcs, TrackStyle.InHand));
        await phone.Walk.FinishAsync();

        IReadOnlyList<SeenOnWalk> seen = phone.Walk.Seen();
        SeenOnWalk wrong = seen.First(street => street.Street.Letterboxes > 0);
        HashSet<int> kept = [.. seen.Where(street => street != wrong).Select(street => street.Index)];
        await phone.Walk.SaveAsync(kept);

        WalkPiece last = phone.Outbox.Pieces()[^1];
        Assert.True(last.Ended);
        Assert.Equal(wrong.Street.Sides.Count, last.Uncovered.Count);
        Assert.All(last.Uncovered, stretch => Assert.Contains(wrong.Street.Sides, side => Fixture.AlbanyCreek().KeyOf(side.Street).ToString() == stretch.Street));
        Assert.Equal(seen.Sum(street => street.Street.Letterboxes) - wrong.Street.Letterboxes, phone.Walk.JustSaved!.Letterboxes);
    }

    [Fact]
    public async Task ADriveIsSentAsDrivenAndNotAsWalked()
    {
        Phone phone = new();
        (WalkPlanner planner, WalkPlan plan) = await AnHourFromChurchAsync(phone);
        List<Arc>[] thirds = Thirds(plan.Arcs);
        List<GpsFix> there = Tracks.Walk(planner.Network, thirds[0], TrackStyle.InHand);
        List<GpsFix> drive = Tracks.Walk(planner.Network, thirds[1], Driving).After(there[^1]);
        List<GpsFix> back = Tracks.Walk(planner.Network, thirds[2], TrackStyle.InHand).After(drive[^1]);
        double driven = thirds[1].Sum(arc => planner.Network[arc.Piece].Length);
        double walked = Follow(planner, there).WalkedMetres + Follow(planner, back).WalkedMetres;
        await phone.Walk.StartAsync(WalkStart.JustWalk([General], await RegionAsync(phone), letterboxing: true));

        await WalkAsync(phone, [.. there, .. drive, .. back]);
        await phone.Walk.FinishAsync();
        IReadOnlyList<DrivenStretch> shown = phone.Walk.Driven();
        await phone.Walk.SaveAsync(phone.Walk.Seen().Select(seen => seen.Index).ToHashSet());

        List<WalkPiece> pieces = phone.Outbox.Pieces();
        Assert.InRange(pieces.Sum(piece => piece.Driven), driven * 0.8, driven * 1.25);
        Assert.InRange(pieces.Sum(piece => piece.Metres), walked * 0.95, walked * 1.05);
        DrivenStretch stretch = Assert.Single(shown);
        Assert.InRange((stretch.From - drive[0].At).TotalSeconds, -15, 15);
    }

    [Fact]
    public void TheMapDrawsDrivingDottedAndWalkingWithLetterboxingOffPlainly()
    {
        DateTimeOffset start = new(2026, 11, 18, 5, 0, 0, TimeSpan.Zero);
        List<GpsFix> fixes = [.. Enumerable.Range(0, 10).Select(minute => new GpsFix(start.AddMinutes(minute), new Routing.GeoPoint(-27.35, 152.96 + minute * 0.001), 5))];
        List<SavedSwitch> switches = [new() { At = start.AddMinutes(3).UtcDateTime, On = false }, new() { At = start.AddMinutes(7).UtcDateTime, On = true }];
        List<DrivenStretch> driven = [new(start.AddMinutes(5), start.AddMinutes(6), 900)];

        IReadOnlyList<Platform.Ui.Maps.MapLine> lines = WalkTrack.Lines(fixes, switches, driven);

        Assert.Equal([Platform.Ui.Maps.MapLineStyle.Walk, Platform.Ui.Maps.MapLineStyle.Walked, Platform.Ui.Maps.MapLineStyle.Connector, Platform.Ui.Maps.MapLineStyle.Walk],
            lines.Select(line => line.Style));
        Assert.All(lines.Zip(lines.Skip(1)), pair => Assert.Equal(pair.First.Points[^1], pair.Second.Points[0]));
    }

    [Fact]
    public async Task HandedOneOutCanBeTakenBackOnlyUntilItsSent()
    {
        Phone phone = new();
        (WalkPlanner planner, WalkPlan plan) = await AnHourFromChurchAsync(phone);
        await phone.Walk.StartAsync(WalkStart.JustWalk([General], await RegionAsync(phone), letterboxing: false));

        await phone.Actions.HandedOutAsync();
        await phone.Actions.HandedOutAsync();
        await phone.Actions.HandedOutAsync();
        await phone.Actions.UndoAsync();
        await phone.Actions.HandedOutAsync();
        await WalkAsync(phone, Tracks.Walk(planner.Network, plan.Arcs.Take(plan.Arcs.Count / 4), TrackStyle.InHand));
        await phone.Actions.UndoAsync();
        await phone.Walk.FinishAsync();
        await phone.Walk.SaveAsync(new HashSet<int>());

        Assert.Equal(3, phone.Outbox.Pieces().Sum(piece => piece.Tracts));
        Assert.Equal(3, phone.Walk.JustSaved!.Tracts);
    }

    [Fact]
    public async Task AJustWalkThatLeavesItsRegionCarriesOnInTheNextAndPicksUpThereAfterTheAppCloses()
    {
        Phone phone = new();
        (WalkPlanner planner, WalkPlan plan) = await AnHourFromChurchAsync(phone);
        List<GpsFix> track = Tracks.Walk(planner.Network, plan.Arcs, TrackStyle.InHand);
        PutTwoRegions(phone, track);
        await phone.Walk.StartAsync(WalkStart.JustWalk([General], await RegionAsync(phone), letterboxing: true));

        await WalkAsync(phone, [.. track.Take(track.Count * 3 / 4)]);
        Phone reopened = new(phone.Location, phone.Preferences);
        PutTwoRegions(reopened, track);
        WalkState state = (await reopened.Walk.LoadAsync())!;
        SavedHandOver handOver = Assert.Single(state.HandOvers);
        reopened.Location.Walk(track.Skip(track.Count * 3 / 4));
        ((StoppedClock)reopened.Clock).Now = track[^1].At.AddSeconds(1);
        await reopened.Walk.DrainAsync();
        await reopened.Walk.FinishAsync();
        await reopened.Walk.SaveAsync(reopened.Walk.Seen().Select(seen => seen.Index).ToHashSet());

        Assert.Equal("next", handOver.RegionId);
        List<WalkPiece> pieces = [.. phone.Outbox.Pieces(), .. reopened.Outbox.Pieces()];
        Assert.Contains(pieces, piece => piece.Region == Phone.RegionId);
        Assert.Equal("next", pieces[^1].Region);
        Assert.Contains(pieces.SelectMany(piece => piece.Covered), stretch => stretch.Region == "next");
        HashSet<int> marked = Homes(planner.Network.Graph, pieces.SelectMany(piece => piece.Covered));
        HashSet<int> expected = Tracks.Homes(planner.Network.Graph, Follow(planner, track).Covered);
        Assert.True(expected.Count(marked.Contains) >= expected.Count * 0.97, $"{expected.Count(marked.Contains)} of {expected.Count} homes marked across the seam");
        Assert.InRange(pieces.Sum(piece => piece.Metres), Follow(planner, track).WalkedMetres * 0.97, Follow(planner, track).WalkedMetres * 1.03);
    }

    private static void PutTwoRegions(Phone phone, List<GpsFix> track)
    {
        StreetGraph graph = Fixture.AlbanyCreek();
        Flat start = graph.Projection.ToFlat(track[0].Point);
        Flat far = graph.Projection.ToFlat(track.MaxBy(fix => Flat.Distance(start, graph.Projection.ToFlat(fix.Point)))!.Point);
        double reach = Flat.Distance(start, far);
        Flat away = (start - far) * (1 / reach);
        Flat core = start + away * (1000 - reach * 0.6);
        phone.Feeds.Put(OutreachMapsFeeds.Regions, Phone.RegionId, Region(Phone.RegionId, Box(graph, core, 50), Box(graph, core, 6000)), OutreachMapsContractsModel.Instance);
        phone.Feeds.Put(OutreachMapsFeeds.Regions, "next", Region("next", Box(graph, far, 3000), Box(graph, far, 6000)), OutreachMapsContractsModel.Instance);
    }

    private static OutreachRegion Region(string id, MapBounds core, MapBounds bounds) => new()
    {
        Id = id, Name = id, Version = 1, Core = core, Bounds = bounds,
        Streets = new MapFile { Url = $"https://media.example/{id}/streets", Bytes = 1 }, Map = new MapFile { Url = $"https://media.example/{id}/map", Bytes = 1 },
    };

    private static MapBounds Box(StreetGraph graph, Flat centre, double half)
    {
        Routing.GeoPoint low = graph.Projection.ToGeo(centre + new Flat(-half, -half));
        Routing.GeoPoint high = graph.Projection.ToGeo(centre + new Flat(half, half));
        return new MapBounds { South = low.Lat, West = low.Lon, North = high.Lat, East = high.Lon };
    }

    private static async Task WalkAsync(Phone phone, IReadOnlyList<GpsFix> track)
    {
        foreach (GpsFix[] stretch in track.Chunk(Math.Max(1, track.Count / 6)))
        {
            phone.Location.Walk(stretch);
            ((StoppedClock)phone.Clock).Now = stretch[^1].At.AddSeconds(1);
            await phone.Walk.DrainAsync();
        }
    }

    private static async Task<OutreachRegion> RegionAsync(Phone phone) =>
        (await phone.Store.LoadAsync()).Regions.First(region => region.Id == Phone.RegionId);

    private static async Task<(WalkPlanner Planner, WalkPlan Plan)> AnHourFromChurchAsync(Phone phone)
    {
        OutreachNow now = await phone.Store.LoadAsync();
        OutreachRegion region = now.Regions[0];
        PlannedWalk planned = WalkPlanning.Plan(now, region, (await phone.Regions.GraphAsync(region))!,
            new WalkAsk(new WalkBudget(60), Fixture.Church, [General], WalkMode.Letterbox), new DateOnly(2026, 11, 14))!;
        return (planned.Planner, planned.Plan);
    }

    private static WalkFollower Follow(WalkPlanner planner, IEnumerable<GpsFix> fixes)
    {
        WalkFollower follower = new(planner.Network.Graph);
        foreach (GpsFix fix in fixes)
            follower.Add(fix);
        return follower;
    }

    private static HashSet<int> Homes(StreetGraph graph, IEnumerable<Contracts.Stretch> stretches) =>
        Tracks.Homes(graph, stretches.Select(stretch => EngineInputs.SideStretch(graph, stretch)).OfType<SideStretch>());

    private static List<Arc>[] Halves(IReadOnlyList<Arc> arcs) => [[.. arcs.Take(arcs.Count / 2)], [.. arcs.Skip(arcs.Count / 2)]];

    private static List<Arc>[] Thirds(IReadOnlyList<Arc> arcs) =>
        [[.. arcs.Take(arcs.Count / 3)], [.. arcs.Skip(arcs.Count / 3).Take(arcs.Count / 3)], [.. arcs.Skip(2 * (arcs.Count / 3))]];
}

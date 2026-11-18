namespace GSBC.ChurchApp.Features.Outreach.Routing.Tests;

public sealed class GoalTests
{
    private static readonly WalkBudget AnHour = new(Minutes: 60);

    [Fact]
    public void AGoalCountsTheAreasLetterboxesDoneSinceItStartedAndNothingBefore()
    {
        (WalkPlanner planner, WalkPlan walk, IReadOnlyList<GeoPoint> area) = AWalkAndAnAreaAroundIt();
        StreetGraph graph = planner.Network.Graph;
        HashSet<int> delivered = Tracks.Homes(graph, walk.DeliveredSides(planner.Network));
        DateOnly walked = Fixture.Today.AddDays(-10);
        List<CoveredStretch> coverage = [.. walk.DeliveredSides(planner.Network).Select(s => new CoveredStretch(s, walked))];

        GoalProgress since = GoalProgress.Of(graph, area, walked.AddDays(-30), coverage);
        GoalProgress after = GoalProgress.Of(graph, area, walked.AddDays(1), coverage);

        Assert.Equal(delivered.Count, since.Done);
        Assert.True(since.Letterboxes > since.Done);
        Assert.Equal(0, after.Done);
        Assert.Equal(since.Letterboxes, after.Letterboxes);
        Assert.Equal(since, GoalProgress.Of(graph, area, walked.AddDays(-30), [.. coverage, .. coverage]));
    }

    [Fact]
    public void LetterboxesNobodyMayDeliverAreLeftOutOfAGoal()
    {
        (WalkPlanner planner, WalkPlan walk, IReadOnlyList<GeoPoint> area) = AWalkAndAnAreaAroundIt();
        StreetGraph graph = planner.Network.Graph;
        SideStretch side = walk.DeliveredSides(planner.Network).First(s => graph.Between(s.Street, s.Side, s.From, s.To).Count >= 2);
        LetterboxRange range = graph.Between(side.Street, side.Side, side.From, side.To);
        OutreachMarks marks = new() { Hostile = new HashSet<uint> { graph.LetterboxAddressKey(range.Start) } };

        GoalProgress all = GoalProgress.Of(graph, area, Fixture.Today, []);

        Assert.Equal(all.Letterboxes - 1, GoalProgress.Of(graph, area, Fixture.Today, [], marks).Letterboxes);
    }

    [Fact]
    public void AGoalAcrossTwoRegionsCountsEachLetterboxInTheOverlapOnce()
    {
        (WalkPlanner planner, WalkPlan walk, IReadOnlyList<GeoPoint> area) = AWalkAndAnAreaAroundIt();
        StreetGraph graph = planner.Network.Graph;
        GeoBounds core = graph.Region.Core;
        double seam = area.Average(p => p.Lon);
        StreetGraph west = graph.WithRegion(graph.Region with { Id = "west", Core = core with { East = seam } });
        StreetGraph east = graph.WithRegion(graph.Region with { Id = "east", Core = core with { West = seam } });
        List<CoveredStretch> coverage = [.. walk.DeliveredSides(planner.Network).Select(s => new CoveredStretch(s, Fixture.Today))];

        GoalProgress whole = GoalProgress.Of(graph, area, Fixture.Today, coverage);
        GoalProgress westHalf = GoalProgress.Of(west, area, Fixture.Today, coverage);
        GoalProgress eastHalf = GoalProgress.Of(east, area, Fixture.Today, coverage);

        Assert.True(westHalf.Letterboxes > 0 && eastHalf.Letterboxes > 0);
        Assert.Equal(whole, westHalf + eastHalf);
    }

    [Fact]
    public void WhenNearbyIsDoneTheStartOfferedIsInAnActiveGoalsArea()
    {
        (WalkPlanner planner, int start) = EverythingDoneNearChurch();
        WalkPlan walk = planner.Plan(start, AnHour);
        StreetGraph graph = planner.Network.Graph;
        Flat centre = graph.Projection.ToFlat(new GeoPoint(-27.36044, 152.96467));
        Flat[] box = [centre + new Flat(-400, -400), centre + new Flat(400, -400), centre + new Flat(400, 400), centre + new Flat(-400, 400)];
        GoalArea goal = new("South of church", box.Select(graph.Projection.ToGeo).ToList());

        StartChoice plain = new ReachFinder(planner).Assess(start, AnHour, walk).Elsewhere!;
        StartChoice preferred = new ReachFinder(planner, [goal]).Assess(start, AnHour, walk).Elsewhere!;

        Assert.Null(plain.Goal);
        Assert.False(Geometry.Inside(box, graph.Projection.ToFlat(plain.Point)));
        Assert.Equal(goal.Name, preferred.Goal);
        Assert.Contains(preferred.Plan.Deliveries.First().Arcs, arc => Geometry.Inside(box, planner.Network.Midpoint(arc.Piece)));
        Assert.True(preferred.Metres > plain.Metres);
    }

    [Fact]
    public void AGoalWithNothingOpenLeavesTheNearestStart()
    {
        (WalkPlanner planner, int start) = EverythingDoneNearChurch();
        WalkPlan walk = planner.Plan(start, AnHour);
        GeoPoint church = Fixture.Church;
        GoalArea done = new("Around church", [new(church.Lat - 0.003, church.Lon - 0.003), new(church.Lat - 0.003, church.Lon + 0.003), new(church.Lat + 0.003, church.Lon + 0.003), new(church.Lat + 0.003, church.Lon - 0.003)]);

        StartChoice withGoal = new ReachFinder(planner, [done]).Assess(start, AnHour, walk).Elsewhere!;

        Assert.Equal(new ReachFinder(planner).Assess(start, AnHour, walk).Elsewhere!.Node, withGoal.Node);
        Assert.Null(withGoal.Goal);
    }

    private static (WalkPlanner Planner, WalkPlan Walk, IReadOnlyList<GeoPoint> Area) AWalkAndAnAreaAroundIt()
    {
        WalkPlanner planner = Fixture.Planner();
        WalkPlan walk = planner.Plan(planner.Start(Fixture.Church), AnHour);
        List<Flat> points = walk.Pieces.Select(planner.Network.Midpoint).ToList();
        Flat low = new(points.Min(p => p.X) - 200, points.Min(p => p.Y) - 200), high = new(points.Max(p => p.X) + 200, points.Max(p => p.Y) + 200);
        LocalProjection projection = planner.Network.Graph.Projection;
        return (planner, walk, [projection.ToGeo(low), projection.ToGeo(new Flat(high.X, low.Y)), projection.ToGeo(high), projection.ToGeo(new Flat(low.X, high.Y))]);
    }

    private static (WalkPlanner Planner, int Start) EverythingDoneNearChurch()
    {
        StreetGraph graph = Fixture.AlbanyCreek();
        Flat church = graph.Projection.ToFlat(Fixture.Church);
        List<CoveredStretch> done = graph.Index.StreetsNear(church, 1200)
            .Where(s => Flat.Distance(graph.PointAt(s, 0.5), church) < 1200)
            .SelectMany(s => new[] { SideStretch.Whole(s, Side.Left), SideStretch.Whole(s, Side.Right) })
            .Select(s => new CoveredStretch(s, Fixture.Today.AddDays(-3)))
            .ToList();
        WalkPlanner planner = Fixture.Planner([new CampaignCoverage("General", done)]);
        return (planner, planner.Start(Fixture.Church));
    }
}

namespace GSBC.ChurchApp.Features.Outreach.Routing.Tests;

public sealed class WalkingWithoutAPlanTests
{
    private static readonly TrackStyle Driving = new(1, 4, 2, KerbMetres: 0, MetresPerSecond: 14);

    [Fact]
    public void WithLetterboxingOffTheWalkCountsDistanceButMarksNoStreets()
    {
        (WalkPlanner planner, WalkPlan plan) = AnHourFromChurch();
        List<Arc>[] thirds = Thirds(plan.Arcs);
        List<GpsFix> first = Tracks.Walk(planner.Network, thirds[0], TrackStyle.InHand);
        List<GpsFix> middle = Tracks.Walk(planner.Network, thirds[1], TrackStyle.InHand).After(first[^1]);
        List<GpsFix> last = Tracks.Walk(planner.Network, thirds[2], TrackStyle.InHand).After(middle[^1]);
        WalkFollower everything = Follow(planner, [.. first, .. middle, .. last]);

        WalkFollower follower = new(planner.Network.Graph);
        Feed(follower, first);
        follower.SetLetterboxing(false, middle[0].At);
        Feed(follower, middle);
        follower.SetLetterboxing(true, last[0].At);
        Feed(follower, last);

        Assert.Equal(OnlyWalking(planner, first, last), Tracks.Homes(planner.Network.Graph, follower.Covered));
        Assert.True(Tracks.Homes(planner.Network.Graph, everything.Covered).Count > Tracks.Homes(planner.Network.Graph, follower.Covered).Count + 20);
        Assert.InRange(follower.WalkedMetres, everything.WalkedMetres * 0.99, everything.WalkedMetres * 1.01);
        Assert.InRange(follower.LetterboxingMetres, follower.WalkedMetres * 0.5, follower.WalkedMetres * 0.8);
    }

    [Fact]
    public void AStretchFasterThanWalkingIsLeftOutAndReported()
    {
        (WalkPlanner planner, WalkPlan plan) = AnHourFromChurch();
        List<Arc>[] thirds = Thirds(plan.Arcs);
        List<GpsFix> walkedThere = Tracks.Walk(planner.Network, thirds[0], TrackStyle.InHand);
        List<GpsFix> drive = Tracks.Walk(planner.Network, thirds[1], Driving).After(walkedThere[^1]);
        List<GpsFix> walkedBack = Tracks.Walk(planner.Network, thirds[2], TrackStyle.InHand).After(drive[^1]);
        double walked = Follow(planner, walkedThere).WalkedMetres + Follow(planner, walkedBack).WalkedMetres;
        double driven = thirds[1].Sum(arc => planner.Network[arc.Piece].Length);

        WalkFollower follower = Follow(planner, [.. walkedThere, .. drive, .. walkedBack]);

        HashSet<int> marked = Tracks.Homes(planner.Network.Graph, follower.Covered);
        HashSet<int> walkedPast = OnlyWalking(planner, walkedThere, walkedBack);
        Assert.True(marked.Count(b => !walkedPast.Contains(b)) <= marked.Count * 0.03);
        Assert.True(walkedPast.Count(marked.Contains) >= walkedPast.Count * 0.97);
        Assert.InRange(follower.WalkedMetres, walked * 0.95, walked * 1.05);
        DrivenStretch stretch = Assert.Single(follower.Driven);
        Assert.InRange(stretch.Metres, driven * 0.8, driven * 1.25);
        Assert.InRange((stretch.From - drive[0].At).TotalSeconds, -15, 15);
        Assert.InRange((stretch.To - drive[^1].At).TotalSeconds, -15, 15);
    }

    [Fact]
    public void ANoisyWalkInAPocketIsNeverTakenForADrive()
    {
        (WalkPlanner planner, WalkPlan plan) = AnHourFromChurch();

        foreach (TrackStyle style in new[] { TrackStyle.InHand, TrackStyle.InPocket, new TrackStyle(5, 8, 4) })
            Assert.Empty(Follow(planner, Tracks.Walk(planner.Network, plan.Arcs, style)).Driven);
    }

    [Fact]
    public void AWalkWithNoPlanListsTheStreetsItSawInTheOrderTheyWereWalked()
    {
        (WalkPlanner planner, WalkPlan plan) = AnHourFromChurch();
        StreetGraph graph = planner.Network.Graph;

        WalkFollower follower = Follow(planner, Tracks.Walk(planner.Network, plan.Arcs, TrackStyle.InHand));
        IReadOnlyList<SeenStreet> seen = follower.Seen();

        Assert.Equal(seen.Select(s => s.Name).Distinct().Count(), seen.Count);
        Assert.Equal(Tracks.Homes(graph, follower.Covered).Count, seen.Sum(s => s.Letterboxes));
        string firstDelivered = graph.Street(planner.Network[plan.Deliveries.First().Arcs[0].Piece].Street).Name;
        Assert.Contains(firstDelivered, seen.Take(2).Select(s => s.Name));
    }

    [Fact]
    public void LettersNotWantedAreNotCountedAmongTheStreetsSeen()
    {
        (WalkPlanner planner, WalkPlan plan) = AnHourFromChurch();
        WalkFollower follower = Follow(planner, Tracks.Walk(planner.Network, plan.Arcs, TrackStyle.InHand));
        SideStretch side = follower.Covered.First(c => planner.Network.Graph.Between(c.Street, c.Side, c.From, c.To).Count >= 3);
        LetterboxRange range = planner.Network.Graph.Between(side.Street, side.Side, side.From, side.To);
        OutreachMarks marks = new() { NoJunkMail = new HashSet<uint> { planner.Network.Graph.LetterboxAddressKey(range.Start) } };

        Assert.Equal(follower.Seen().Sum(s => s.Letterboxes) - 1, follower.Seen(marks).Sum(s => s.Letterboxes));
    }

    [Fact]
    public void AWalkHandedOverToTheNextRegionLosesNothingAtTheSeamAndCountsNothingTwice()
    {
        (WalkPlanner planner, WalkPlan plan) = AnHourFromChurch();
        StreetGraph here = planner.Network.Graph;
        StreetGraph next = here.WithRegion(here.Region with { Id = "next" });
        List<GpsFix> track = Tracks.Walk(planner.Network, plan.Arcs, TrackStyle.InHand);
        WalkFollower whole = Follow(planner, track);
        int seam = track.Count / 2;

        WalkFollower before = new(here);
        before.SetLetterboxing(false, track[seam - 200].At);
        before.SetLetterboxing(true, track[seam - 100].At);
        Feed(before, track.Take(seam + 1));
        WalkFollower after = before.HandOver(next, track[seam].At);
        Feed(after, track.Skip(seam + 1));
        WalkFollower straight = new(here);
        straight.SetLetterboxing(false, track[seam - 200].At);
        straight.SetLetterboxing(true, track[seam - 100].At);
        Feed(straight, track);

        HashSet<int> expected = Tracks.Homes(here, straight.Covered);
        HashSet<int> marked = Tracks.Homes(here, before.Covered);
        marked.UnionWith(Tracks.Homes(next, after.Covered));
        Assert.True(expected.Count(marked.Contains) >= expected.Count * 0.99);
        Assert.True(marked.Count(b => !expected.Contains(b)) <= expected.Count * 0.01);
        Assert.InRange(before.WalkedMetres + after.WalkedMetres, whole.WalkedMetres * 0.99, whole.WalkedMetres * 1.01);
    }

    private static (WalkPlanner Planner, WalkPlan Plan) AnHourFromChurch()
    {
        WalkPlanner planner = Fixture.Planner();
        return (planner, planner.Plan(planner.Start(Fixture.Church), new WalkBudget(Minutes: 60)));
    }

    private static List<Arc>[] Thirds(IReadOnlyList<Arc> arcs) =>
        [[.. arcs.Take(arcs.Count / 3)], [.. arcs.Skip(arcs.Count / 3).Take(arcs.Count / 3)], [.. arcs.Skip(2 * (arcs.Count / 3))]];

    private static HashSet<int> OnlyWalking(WalkPlanner planner, List<GpsFix> before, List<GpsFix> after)
    {
        HashSet<int> homes = Tracks.Homes(planner.Network.Graph, Follow(planner, before).Covered);
        homes.UnionWith(Tracks.Homes(planner.Network.Graph, Follow(planner, after).Covered));
        return homes;
    }

    private static WalkFollower Follow(WalkPlanner planner, IEnumerable<GpsFix> fixes)
    {
        WalkFollower follower = new(planner.Network.Graph);
        Feed(follower, fixes);
        return follower;
    }

    private static void Feed(WalkFollower follower, IEnumerable<GpsFix> fixes)
    {
        foreach (GpsFix fix in fixes)
            follower.Add(fix);
    }
}

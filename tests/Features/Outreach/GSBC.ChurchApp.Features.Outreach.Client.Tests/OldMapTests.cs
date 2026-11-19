using GSBC.ChurchApp.Features.Outreach.Admin;
using GSBC.ChurchApp.Features.Outreach.Contracts;
using GSBC.ChurchApp.Features.Outreach.Routing;
using GSBC.ChurchApp.Platform.Ui.Maps;
using RecordStretch = GSBC.ChurchApp.Features.Outreach.Contracts.Stretch;
using GeoPoint = GSBC.ChurchApp.Features.Outreach.Routing.GeoPoint;

namespace GSBC.ChurchApp.Features.Outreach.Client.Tests;

public sealed class OldMapTests
{
    [Fact]
    public void AStreetFromAnOldMapIsSentAsBothWholeSidesWithHomesTheServerAccepts()
    {
        StreetGraph graph = Fixture.AlbanyCreek();
        OldMapStreets chosen = new();
        chosen.Add(graph, Enumerable.Range(0, graph.StreetCount).Take(400));

        IReadOnlyList<RecordStretch> stretches = chosen.Stretches();

        Assert.NotEmpty(stretches);
        Assert.All(stretches, stretch => Assert.True(OutreachRules.IsValid(stretch)));
        Assert.All(stretches, stretch => Assert.Equal((0, OutreachRules.WholeStreet), (stretch.From, stretch.To)));
        Assert.All(stretches, stretch => Assert.True(stretch.Letterboxes > 0));
        Assert.Equal(chosen.Letterboxes, stretches.Sum(stretch => stretch.Letterboxes));
        Assert.Equal(chosen.Sides, stretches.Count);
    }

    [Fact]
    public void BrushingAlongAStreetChoosesItClickingItAgainTakesItAwayAndUndoPutsEachBack()
    {
        StreetGraph graph = Fixture.AlbanyCreek();
        int street = Enumerable.Range(0, graph.StreetCount).First(each => graph.Street(each).CanDeliver && graph.Homes(each) > 10 && graph.Street(each).Length > 150);
        List<MapPoint> stroke = [.. graph.ShapePoints(street, 0.2, 0.8).Select(point => new MapPoint(point.Lat, point.Lon))];

        OldMapStreets chosen = new();
        chosen.Add(graph, OldMapStreets.Along(graph, stroke));

        Assert.True(chosen.Has(graph, street));
        Assert.False(chosen.Toggle(graph, street));
        Assert.False(chosen.Has(graph, street));
        chosen.Undo();
        Assert.True(chosen.Has(graph, street));
        chosen.Undo();
        Assert.Equal(0, chosen.Streets);
        Assert.False(chosen.CanUndo);
    }

    [Fact]
    public void DrawingRoundStreetsChoosesThoseWhoseMiddleIsInsideAndInTheRegionThatOwnsThem()
    {
        StreetGraph graph = Fixture.AlbanyCreek();
        GeoBounds bounds = graph.Region.Bounds;
        double split = (bounds.West + bounds.East) / 2;
        List<MapPoint> westHalf = [new(bounds.South, bounds.West), new(bounds.North, bounds.West), new(bounds.North, split), new(bounds.South, split)];

        IReadOnlyList<int> all = OldMapStreets.InArea(graph, westHalf, _ => true);
        IReadOnlyList<int> owned = OldMapStreets.InArea(graph, westHalf, point => point.Lat > (bounds.South + bounds.North) / 2);

        Assert.NotEmpty(all);
        Assert.All(all, street => Assert.True(Middle(graph, street).Lon < split));
        Assert.True(owned.Count < all.Count);
        Assert.All(owned, street => Assert.True(Middle(graph, street).Lat > (bounds.South + bounds.North) / 2));
    }

    [Fact]
    public void AnOldMapDatedToAMonthCountsFromTheMiddleOfItAndNeverFromAfterToday()
    {
        DateOnly today = new(2026, 11, 9);

        Assert.Equal(new DateOnly(2025, 3, 15), new OldMapMonth(2025, 3).DayFor(today));
        Assert.Equal(today, new OldMapMonth(2026, 11).DayFor(today));
        Assert.True(new OldMapMonth(2026, 12).IsAfter(today));
        Assert.Equal(new OldMapMonth(2026, 11), OldMapMonth.Choices(today)[0]);
        Assert.Equal(new OldMapMonth(OldMapMonth.EarliestYear, 1), OldMapMonth.Choices(today)[^1]);
    }

    private static GeoPoint Middle(StreetGraph graph, int street) => graph.Projection.ToGeo(graph.PointAt(street, graph.Street(street).Length / 2));
}

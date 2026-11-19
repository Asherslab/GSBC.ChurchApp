using GSBC.ChurchApp.Features.Outreach.Client.Phone;
using GSBC.ChurchApp.Features.Outreach.Contracts;
using GSBC.ChurchApp.Features.Outreach.Routing;
using GSBC.ChurchApp.Platform.Ui.Maps;
using CoveredStretch = GSBC.ChurchApp.Features.Outreach.Contracts.CoveredStretch;
using GeoPoint = GSBC.ChurchApp.Features.Outreach.Contracts.GeoPoint;

namespace GSBC.ChurchApp.Features.Outreach.Client.Tests;

public sealed class PhoneCoverageTests
{
    private static readonly DateOnly Today = new(2026, 12, 1);
    private const int RestDays = 84;

    [Fact]
    public void OnlyTheChosenCampaignsWithinTheRestPeriodCountAsDoneLately()
    {
        StreetGraph graph = Fixture.AlbanyCreek();
        int street = BusyStreet(graph);
        MapFrame all = Everywhere(graph);

        LetterboxTally untouched = PhoneCoverage.Build(graph, [], ["carols"], OutreachMarks.None, RestDays, Today).In(all);
        LetterboxTally carols = PhoneCoverage.Build(graph, [Done(graph, street, "carols", Today.AddDays(-3))], ["carols"], OutreachMarks.None, RestDays, Today).In(all);
        LetterboxTally other = PhoneCoverage.Build(graph, [Done(graph, street, "easter", Today.AddDays(-3))], ["carols"], OutreachMarks.None, RestDays, Today).In(all);
        LetterboxTally old = PhoneCoverage.Build(graph, [Done(graph, street, "carols", Today.AddDays(-RestDays - 1))], ["carols"], OutreachMarks.None, RestDays, Today).In(all);

        Assert.Equal(0, untouched.Done);
        Assert.Equal(untouched.Letterboxes, carols.Letterboxes);
        Assert.InRange(carols.Done, 1, graph.Homes(street));
        Assert.Equal(0, other.Done);
        Assert.Equal(0, old.Done);
    }

    [Fact]
    public void AGoalShowsAStreetDoneSinceItStartedAsDoneAndOneDoneBeforeAsStillToDo()
    {
        StreetGraph graph = Fixture.AlbanyCreek();
        int street = BusyStreet(graph);
        Goal goal = new() { Name = "Around the church", Campaign = "carols", StartsOn = "2026-11-15", Area = Around(graph, street) };

        GoalStreets before = For(graph, goal, Done(graph, street, "carols", new DateOnly(2026, 11, 10)));
        GoalStreets since = For(graph, goal, Done(graph, street, "carols", new DateOnly(2026, 11, 20)));
        GoalStreets otherCampaign = For(graph, goal, Done(graph, street, "easter", new DateOnly(2026, 11, 20)));
        goal.Campaign = "";
        GoalStreets anyCampaign = For(graph, goal, Done(graph, street, "easter", new DateOnly(2026, 11, 20)));

        Assert.True(since.ToDo.Count < before.ToDo.Count);
        Assert.Empty(before.Done);
        Assert.NotEmpty(since.Done);
        Assert.Equal(before.ToDo.Count, otherCampaign.ToDo.Count);
        Assert.Empty(otherCampaign.Done);
        Assert.Equal(since.ToDo.Count, anyCampaign.ToDo.Count);
    }

    [Fact]
    public void AStreetCountsAsInViewWhenTheMiddleOfItIs()
    {
        StreetGraph graph = Fixture.AlbanyCreek();
        int street = BusyStreet(graph);
        Routing.GeoPoint middle = graph.Projection.ToGeo(graph.PointAt(street, 0.5));
        MapFrame aroundTheMiddle = new(middle.Lat - 0.0001, middle.Lon - 0.0001, middle.Lat + 0.0001, middle.Lon + 0.0001);

        LetterboxTally inView = PhoneCoverage.Build(graph, [], ["carols"], OutreachMarks.None, RestDays, Today).In(aroundTheMiddle);

        Assert.True(inView.Letterboxes >= graph.Homes(street), $"{inView.Letterboxes} letterboxes in view, {graph.Homes(street)} on the street");
    }

    private static GoalStreets For(StreetGraph graph, Goal goal, StreetCoverage coverage) =>
        PhoneCoverage.ForGoal(graph, goal, [coverage], OutreachMarks.None, RestDays, Today)!;

    private static int BusyStreet(StreetGraph graph) =>
        Enumerable.Range(0, graph.StreetCount).First(street => graph.Street(street).CanDeliver && graph.Homes(street, Side.Left) >= 6 && graph.Homes(street, Side.Right) >= 6);

    private static StreetCoverage Done(StreetGraph graph, int street, string campaign, DateOnly on) => new()
    {
        Campaign = campaign,
        Street = graph.KeyOf(street).ToString(),
        Stretches =
        [
            new CoveredStretch { Side = StreetSide.Left, From = 0, To = OutreachRules.WholeStreet, At = on.ToDateTime(new TimeOnly(2, 0), DateTimeKind.Utc) },
            new CoveredStretch { Side = StreetSide.Right, From = 0, To = OutreachRules.WholeStreet, At = on.ToDateTime(new TimeOnly(2, 0), DateTimeKind.Utc) },
        ],
    };

    private static List<GeoPoint> Around(StreetGraph graph, int street)
    {
        IReadOnlyList<Routing.GeoPoint> shape = graph.ShapePoints(street);
        double south = shape.Min(point => point.Lat) - 0.0003, north = shape.Max(point => point.Lat) + 0.0003;
        double west = shape.Min(point => point.Lon) - 0.0003, east = shape.Max(point => point.Lon) + 0.0003;
        return
        [
            new GeoPoint { Lat = south, Lng = west }, new GeoPoint { Lat = south, Lng = east },
            new GeoPoint { Lat = north, Lng = east }, new GeoPoint { Lat = north, Lng = west },
        ];
    }

    private static MapFrame Everywhere(StreetGraph graph) =>
        new(graph.Region.Bounds.South, graph.Region.Bounds.West, graph.Region.Bounds.North, graph.Region.Bounds.East);
}

using GSBC.ChurchApp.Features.Outreach.Client.Phone;
using GSBC.ChurchApp.Features.Outreach.Contracts;
using GSBC.ChurchApp.Features.Outreach.Maps.Contracts;
using RoutingPoint = GSBC.ChurchApp.Features.Outreach.Routing.GeoPoint;

namespace GSBC.ChurchApp.Features.Outreach.Client.Tests;

public sealed class CoverageScreenTests
{
    private static readonly Campaign Carols = new() { Id = "carols", Name = "Carols", Regions = ["east"] };
    private static readonly Campaign General = new() { Id = "general", Name = "General", General = true };

    [Fact]
    public void TheMapShowsWhatYouCarryUntilYouChooseAndNeverAFinishedCampaign()
    {
        IReadOnlyList<Campaign> choosable = [General, Carols];

        Assert.Equal(["carols"], CoverageScreen.Shown(null, ["carols"], choosable));
        Assert.Equal(["general", "carols"], CoverageScreen.Shown(["general", "carols"], ["carols"], choosable));
        Assert.Equal(["carols"], CoverageScreen.Shown(["easter-2025"], ["carols"], choosable));
    }

    [Fact]
    public void AGoalOpensOnItsOwnRegionWhereverYouAre()
    {
        OutreachNow now = OutreachNow.Empty with { Campaigns = [General, Carols], Regions = [Square("west", 152.90), Square("east", 152.95)] };
        Goal goal = new()
        {
            Id = "g", Area = [new() { Lat = -27.34, Lng = 152.96 }, new() { Lat = -27.34, Lng = 152.97 }, new() { Lat = -27.33, Lng = 152.97 }],
        };
        RoutingPoint inTheWest = new(-27.33, 152.92);

        Assert.Equal("east", CoverageScreen.RegionFor(now, goal, inTheWest, ["general"])?.Id);
        Assert.Equal("west", CoverageScreen.RegionFor(now, null, inTheWest, ["carols"])?.Id);
        Assert.Equal("east", CoverageScreen.RegionFor(now, null, null, ["carols"])?.Id);
    }

    private static OutreachRegion Square(string id, double west) => new()
    {
        Id = id,
        Core = new MapBounds { South = -27.36, West = west, North = -27.31, East = west + 0.05 },
        Bounds = new MapBounds { South = -27.37, West = west - 0.01, North = -27.30, East = west + 0.06 },
    };
}

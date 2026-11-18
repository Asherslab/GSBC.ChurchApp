namespace GSBC.ChurchApp.Features.Outreach.Routing.Tests;

public sealed class RegionHandOverTests
{
    private const double Lat = -27.35;
    private const double KmOfLongitude = 0.0101;

    private static readonly StreetRegion West = Region("west", 152.90, 153.00);
    private static readonly StreetRegion East = Region("east", 153.00, 153.10);
    private static readonly IReadOnlyList<StreetRegion> Both = [West, East];

    [Fact]
    public void AWalkStaysInItsRegionUntilItIsWellIntoTheOverlap()
    {
        Assert.Null(RegionHandOver.Next(West, Both, new GeoPoint(Lat, 153.00 + 0.5 * KmOfLongitude)));
        Assert.Equal(East, RegionHandOver.Next(West, Both, new GeoPoint(Lat, 153.00 + 1.5 * KmOfLongitude)));
    }

    [Fact]
    public void WalkingBackAcrossTheSeamDoesNotFlickBetweenRegions()
    {
        Assert.Null(RegionHandOver.Next(East, Both, new GeoPoint(Lat, 153.00 - 0.5 * KmOfLongitude)));
        Assert.Equal(West, RegionHandOver.Next(East, Both, new GeoPoint(Lat, 153.00 - 1.5 * KmOfLongitude)));
    }

    [Fact]
    public void BeyondEveryRegionTheWalkKeepsTheOneItHas()
    {
        Assert.Null(RegionHandOver.Next(East, Both, new GeoPoint(Lat, 153.10 + 5 * KmOfLongitude)));
        Assert.Null(RegionHandOver.For(Both, new GeoPoint(Lat, 153.10 + 5 * KmOfLongitude)));
    }

    [Fact]
    public void AWalkStartsInTheRegionWhoseCoreHoldsIt()
    {
        Assert.Equal(East, RegionHandOver.For(Both, new GeoPoint(Lat, 153.00 + 0.5 * KmOfLongitude)));
        Assert.Equal(West, RegionHandOver.For(Both, new GeoPoint(Lat, 153.00 - 0.5 * KmOfLongitude)));
    }

    private static StreetRegion Region(string id, double west, double east) =>
        new(id, id, 1, DateTimeOffset.UnixEpoch, new GeoBounds(Lat - 0.11, west - 2 * KmOfLongitude, Lat + 0.11, east + 2 * KmOfLongitude),
            new GeoBounds(Lat - 0.09, west, Lat + 0.09, east), new GeoPoint(Lat, (west + east) / 2), "");
}

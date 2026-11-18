namespace GSBC.ChurchApp.Features.Outreach.Routing;

public static class RegionHandOver
{
    private const double SeamMetres = 1000;

    public static StreetRegion? For(IReadOnlyList<StreetRegion> regions, GeoPoint point) =>
        regions.Where(r => r.Bounds.Contains(point)).MinBy(r => MetresOutside(r.Core, point));

    public static StreetRegion? Next(StreetRegion current, IReadOnlyList<StreetRegion> regions, GeoPoint point)
    {
        if (MetresOutside(current.Core, point) <= SeamMetres)
            return null;
        StreetRegion? next = For(regions, point);
        return next is null || next.Id == current.Id || MetresOutside(next.Core, point) >= MetresOutside(current.Core, point) ? null : next;
    }

    private static double MetresOutside(GeoBounds core, GeoPoint point)
    {
        LocalProjection projection = new(core.Centre);
        Flat low = projection.ToFlat(new GeoPoint(core.South, core.West));
        Flat high = projection.ToFlat(new GeoPoint(core.North, core.East));
        Flat at = projection.ToFlat(point);
        double dx = Math.Max(0, Math.Max(low.X - at.X, at.X - high.X));
        double dy = Math.Max(0, Math.Max(low.Y - at.Y, at.Y - high.Y));
        return Math.Sqrt(dx * dx + dy * dy);
    }
}

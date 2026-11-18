using GSBC.ChurchApp.Features.Outreach.Contracts;
using GSBC.ChurchApp.Features.Outreach.Maps.Contracts;

namespace GSBC.ChurchApp.Features.Outreach.Api;

internal static class AreaRules
{
    public static List<string> SquaresTouched(IReadOnlyList<GeoPoint> area, IEnumerable<RegionSquare> squares) =>
        area.Count < 3 ? [] : [.. squares.Where(square => Touches(area, square)).Select(square => square.RegionId).Distinct().Order(StringComparer.Ordinal)];

    private static bool Touches(IReadOnlyList<GeoPoint> area, RegionSquare square)
    {
        if (area.Any(point => Inside(square, point)))
            return true;
        GeoPoint[] corners =
        [
            new() { Lat = square.South, Lng = square.West }, new() { Lat = square.South, Lng = square.East },
            new() { Lat = square.North, Lng = square.East }, new() { Lat = square.North, Lng = square.West },
        ];
        if (corners.Any(corner => OutreachRules.Contains(area, corner)))
            return true;
        for (int i = 0, j = area.Count - 1; i < area.Count; j = i++)
            for (int k = 0; k < corners.Length; k++)
                if (Cross(area[j], area[i], corners[k], corners[(k + 1) % corners.Length]))
                    return true;
        return false;
    }

    private static bool Inside(RegionSquare square, GeoPoint point) =>
        point.Lat >= square.South && point.Lat <= square.North && point.Lng >= square.West && point.Lng <= square.East;

    private static bool Cross(GeoPoint a, GeoPoint b, GeoPoint c, GeoPoint d)
    {
        double one = Turn(a, b, c), two = Turn(a, b, d), three = Turn(c, d, a), four = Turn(c, d, b);
        return one * two < 0 && three * four < 0;
    }

    private static double Turn(GeoPoint from, GeoPoint to, GeoPoint point) =>
        (to.Lng - from.Lng) * (point.Lat - from.Lat) - (to.Lat - from.Lat) * (point.Lng - from.Lng);
}

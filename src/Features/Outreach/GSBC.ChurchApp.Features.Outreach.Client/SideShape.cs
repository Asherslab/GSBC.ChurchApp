using GSBC.ChurchApp.Features.Outreach.Routing;
using GSBC.ChurchApp.Platform.Ui.Maps;

namespace GSBC.ChurchApp.Features.Outreach.Client;

public static class SideShape
{
    private const double SideOffsetMetres = 3.5;

    public static IReadOnlyList<MapPoint> Of(StreetGraph graph, SideStretch stretch)
    {
        IReadOnlyList<Flat> flats = graph.ShapeBetween(stretch.Street, stretch.From, stretch.To);
        double towards = stretch.Side == Side.Left ? 1 : -1;
        List<MapPoint> points = new(flats.Count);
        for (int index = 0; index < flats.Count; index++)
        {
            Flat ahead = flats[Math.Min(index + 1, flats.Count - 1)] - flats[Math.Max(index - 1, 0)];
            Flat across = ahead.Length == 0 ? new Flat(0, 0) : new Flat(-ahead.Y, ahead.X) * (towards * SideOffsetMetres / ahead.Length);
            GeoPoint point = graph.Projection.ToGeo(flats[index] + across);
            points.Add(new MapPoint(point.Lat, point.Lon));
        }
        return points;
    }
}

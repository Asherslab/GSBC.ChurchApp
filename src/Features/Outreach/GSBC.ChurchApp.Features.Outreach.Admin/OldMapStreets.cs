using GSBC.ChurchApp.Features.Outreach.Client;
using GSBC.ChurchApp.Features.Outreach.Contracts;
using GSBC.ChurchApp.Features.Outreach.Routing;
using GSBC.ChurchApp.Platform.Ui.Maps;
using RecordStretch = GSBC.ChurchApp.Features.Outreach.Contracts.Stretch;
using RoutingPoint = GSBC.ChurchApp.Features.Outreach.Routing.GeoPoint;
using GeoPoint = GSBC.ChurchApp.Features.Outreach.Contracts.GeoPoint;

namespace GSBC.ChurchApp.Features.Outreach.Admin;

public sealed class OldMapStreets
{
    private const double BrushReachMetres = 20;
    private const double BrushStepMetres = 8;
    private readonly Dictionary<string, (StreetGraph Graph, int Street)> _chosen = [];
    private readonly Stack<Dictionary<string, (StreetGraph Graph, int Street)>> _before = [];

    public int Streets => _chosen.Count;

    public int Sides => _chosen.Values.Sum(each => SidesWithHomes(each.Graph, each.Street).Count());

    public int Letterboxes => _chosen.Values.Sum(each => each.Graph.Homes(each.Street));

    public bool CanUndo => _before.Count > 0;

    public bool Has(StreetGraph graph, int street) => _chosen.ContainsKey(Key(graph, street));

    public bool Toggle(StreetGraph graph, int street)
    {
        string key = Key(graph, street);
        if (!_chosen.ContainsKey(key) && !Deliverable(graph, street))
            return false;
        _before.Push(new(_chosen));
        if (_chosen.Remove(key))
            return false;
        _chosen[key] = (graph, street);
        return true;
    }

    public int Add(StreetGraph graph, IEnumerable<int> streets)
    {
        Dictionary<string, (StreetGraph Graph, int Street)> before = new(_chosen);
        int added = 0;
        foreach (int street in streets.Where(street => Deliverable(graph, street)))
            if (_chosen.TryAdd(Key(graph, street), (graph, street)))
                added++;
        if (added > 0)
            _before.Push(before);
        return added;
    }

    public void Undo()
    {
        if (!_before.TryPop(out Dictionary<string, (StreetGraph Graph, int Street)>? before))
            return;
        _chosen.Clear();
        foreach ((string key, (StreetGraph Graph, int Street) street) in before)
            _chosen[key] = street;
    }

    public void Clear()
    {
        _chosen.Clear();
        _before.Clear();
    }

    public IReadOnlyList<RecordStretch> Stretches() =>
    [
        .. _chosen.Values.SelectMany(each => SidesWithHomes(each.Graph, each.Street)
            .Select(side => EngineInputs.Stretch(each.Graph, each.Graph.Region.Id, each.Graph.Region.Version, new SideStretch(each.Street, side, 0, 1)))),
    ];

    public IReadOnlyList<IReadOnlyList<MapPoint>> Shapes() =>
        [.. _chosen.Values.Select(each => (IReadOnlyList<MapPoint>)[.. each.Graph.ShapePoints(each.Street).Select(point => new MapPoint(point.Lat, point.Lon))])];

    public string? MostlyIn() =>
        _chosen.Values.GroupBy(each => each.Graph.Region.Name).OrderByDescending(region => region.Count()).Select(region => region.Key).FirstOrDefault();

    public static int? StreetAt(StreetGraph graph, MapPoint point, double reachMetres) =>
        graph.Index.Nearest(graph.Projection.ToFlat(new RoutingPoint(point.Lat, point.Lon)), reachMetres, street => Deliverable(graph, street))?.Street;

    public static IReadOnlyList<int> InArea(StreetGraph graph, IReadOnlyList<MapPoint> area, Func<MapPoint, bool> owns)
    {
        List<GeoPoint> polygon = [.. area.Select(point => new GeoPoint { Lat = point.Lat, Lng = point.Lon })];
        List<int> inside = [];
        for (int street = 0; street < graph.StreetCount; street++)
        {
            if (!Deliverable(graph, street))
                continue;
            RoutingPoint middle = graph.Projection.ToGeo(graph.PointAt(street, graph.Street(street).Length / 2));
            if (owns(new MapPoint(middle.Lat, middle.Lon)) && OutreachRules.Contains(polygon, new GeoPoint { Lat = middle.Lat, Lng = middle.Lon }))
                inside.Add(street);
        }
        return inside;
    }

    public static IReadOnlyList<int> Along(StreetGraph graph, IReadOnlyList<MapPoint> stroke)
    {
        List<int> streets = [];
        HashSet<int> seen = [];
        foreach (Flat flat in Walked(graph, stroke))
            if (graph.Index.Nearest(flat, BrushReachMetres, street => Deliverable(graph, street)) is { } near && seen.Add(near.Street))
                streets.Add(near.Street);
        return streets;
    }

    private static IEnumerable<Flat> Walked(StreetGraph graph, IReadOnlyList<MapPoint> stroke)
    {
        List<Flat> flats = [.. stroke.Select(point => graph.Projection.ToFlat(new RoutingPoint(point.Lat, point.Lon)))];
        if (flats.Count == 1)
            yield return flats[0];
        for (int index = 1; index < flats.Count; index++)
        {
            Flat step = flats[index] - flats[index - 1];
            int steps = Math.Max(1, (int)Math.Ceiling(step.Length / BrushStepMetres));
            for (int part = index == 1 ? 0 : 1; part <= steps; part++)
                yield return flats[index - 1] + step * (part / (double)steps);
        }
    }

    private static IEnumerable<Side> SidesWithHomes(StreetGraph graph, int street) =>
        new[] { Side.Left, Side.Right }.Where(side => graph.Homes(street, side) > 0);

    private static bool Deliverable(StreetGraph graph, int street) => graph.Street(street).CanDeliver && graph.Homes(street) > 0;

    private static string Key(StreetGraph graph, int street) => graph.KeyOf(street).ToString();
}

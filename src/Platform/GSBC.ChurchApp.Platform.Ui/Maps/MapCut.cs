namespace GSBC.ChurchApp.Platform.Ui.Maps;

public sealed record MapCutPieces(IReadOnlyList<MapPoint> Line, IReadOnlyList<IReadOnlyList<MapPoint>> Pieces, bool CarriedFromStart = false, bool CarriedToEnd = false)
{
    public bool Cuts => Pieces.Count > 1;

    public IReadOnlyList<MapPoint>? PieceAt(MapPoint point) => Pieces.Where(piece => MapCut.Contains(piece, point)).MinBy(MapCut.Size);
}

public static class MapCut
{
    private const double OnEdge = 1e-9;

    public static MapCutPieces Along(IReadOnlyList<MapPoint> area, IReadOnlyList<MapPoint> line)
    {
        List<MapPoint> ring = Open(area);
        if (ring.Count < 3 || line.Count < 2)
            return new MapCutPieces(line, [ring]);
        List<MapPoint> carried = CarriedToTheEdge(ring, line);
        List<List<MapPoint>> pieces = [ring];
        foreach (List<MapPoint> chord in Chords(ring, carried))
        {
            int index = pieces.FindIndex(piece => Contains(piece, Inward(chord)));
            if (index >= 0 && Split(pieces[index], chord) is { } halves)
                pieces.Splice(index, halves);
        }
        return new MapCutPieces(carried, pieces, carried[0] != line[0], carried[^1] != line[^1]);
    }

    public static bool Contains(IReadOnlyList<MapPoint> ring, MapPoint point)
    {
        bool inside = false;
        for (int i = 0, j = ring.Count - 1; i < ring.Count; j = i++)
        {
            MapPoint a = ring[i], b = ring[j];
            if (a.Lat > point.Lat != b.Lat > point.Lat && point.Lon < (b.Lon - a.Lon) * (point.Lat - a.Lat) / (b.Lat - a.Lat) + a.Lon)
                inside = !inside;
        }
        return inside;
    }

    public static MapPoint Middle(IReadOnlyList<MapPoint> ring)
    {
        double south = ring.Min(point => point.Lat), north = ring.Max(point => point.Lat);
        (MapPoint Point, double Width) widest = (ring[0], -1);
        for (int band = 1; band < 16; band++)
        {
            double lat = south + (north - south) * band / 16;
            List<double> crossings = [];
            for (int i = 0, j = ring.Count - 1; i < ring.Count; j = i++)
            {
                MapPoint a = ring[i], b = ring[j];
                if (a.Lat > lat != b.Lat > lat)
                    crossings.Add(a.Lon + (b.Lon - a.Lon) * (lat - a.Lat) / (b.Lat - a.Lat));
            }
            crossings.Sort();
            for (int k = 0; k + 1 < crossings.Count; k += 2)
            {
                double width = (crossings[k + 1] - crossings[k]) * (1 - Math.Abs(band - 8) / 16.0);
                if (width > widest.Width)
                    widest = (new MapPoint(lat, (crossings[k] + crossings[k + 1]) / 2), width);
            }
        }
        return widest.Point;
    }

    public static double Size(IReadOnlyList<MapPoint> ring)
    {
        double twice = 0;
        for (int i = 0, j = ring.Count - 1; i < ring.Count; j = i++)
            twice += ring[j].Lon * ring[i].Lat - ring[i].Lon * ring[j].Lat;
        return Math.Abs(twice / 2);
    }

    private static List<MapPoint> Open(IReadOnlyList<MapPoint> area) =>
        area.Count > 1 && area[0] == area[^1] ? [.. area.Take(area.Count - 1)] : [.. area];

    private static List<MapPoint> CarriedToTheEdge(List<MapPoint> ring, IReadOnlyList<MapPoint> line)
    {
        List<MapPoint> carried = [.. line];
        if (Contains(ring, line[0]) && FirstHit(ring, line[0], Away(line[1], line[0])) is { } start)
            carried.Insert(0, start);
        if (Contains(ring, line[^1]) && FirstHit(ring, line[^1], Away(line[^2], line[^1])) is { } end)
            carried.Add(end);
        return carried;
    }

    private static (double Lon, double Lat) Away(MapPoint from, MapPoint to) => (to.Lon - from.Lon, to.Lat - from.Lat);

    private static MapPoint? FirstHit(List<MapPoint> ring, MapPoint from, (double Lon, double Lat) direction)
    {
        double nearest = double.MaxValue;
        for (int i = 0; i < ring.Count; i++)
        {
            MapPoint a = ring[i], b = ring[(i + 1) % ring.Count];
            if (Crossing(from, direction, a, b) is ({ } along, { } across) && along > OnEdge && across is >= 0 and <= 1)
                nearest = Math.Min(nearest, along);
        }
        return nearest == double.MaxValue ? null : new MapPoint(from.Lat + direction.Lat * nearest, from.Lon + direction.Lon * nearest);
    }

    private static (double Along, double Across)? Crossing(MapPoint from, (double Lon, double Lat) direction, MapPoint a, MapPoint b)
    {
        double edgeLon = b.Lon - a.Lon, edgeLat = b.Lat - a.Lat;
        double denominator = direction.Lon * edgeLat - direction.Lat * edgeLon;
        if (Math.Abs(denominator) < 1e-18)
            return null;
        double offLon = a.Lon - from.Lon, offLat = a.Lat - from.Lat;
        return ((offLon * edgeLat - offLat * edgeLon) / denominator, (offLon * direction.Lat - offLat * direction.Lon) / denominator);
    }

    private static IEnumerable<List<MapPoint>> Chords(List<MapPoint> ring, List<MapPoint> line)
    {
        List<MapPoint>? chord = null;
        for (int s = 0; s + 1 < line.Count; s++)
        {
            MapPoint from = line[s], to = line[s + 1];
            List<double> stops = [0, .. EdgeCrossings(ring, from, to), 1];
            for (int k = 0; k + 1 < stops.Count; k++)
            {
                MapPoint start = At(from, to, stops[k]), stop = At(from, to, stops[k + 1]);
                if (stops[k + 1] - stops[k] < OnEdge)
                    continue;
                bool crossedIn = k > 0 || s == 0 && OnBoundary(ring, start);
                if (!Contains(ring, At(start, stop, 0.5)))
                {
                    chord = null;
                    continue;
                }
                if (chord is null && crossedIn)
                    chord = [start];
                if (chord is null)
                    continue;
                chord.Add(stop);
                bool crossedOut = k + 2 < stops.Count || s + 2 == line.Count && OnBoundary(ring, stop);
                if (crossedOut && chord.Count >= 2)
                {
                    yield return chord;
                    chord = null;
                }
            }
        }
    }

    private static IEnumerable<double> EdgeCrossings(List<MapPoint> ring, MapPoint from, MapPoint to)
    {
        (double Lon, double Lat) direction = Away(from, to);
        List<double> hits = [];
        for (int i = 0; i < ring.Count; i++)
        {
            if (Crossing(from, direction, ring[i], ring[(i + 1) % ring.Count]) is ({ } along, { } across) && along is > OnEdge and < 1 - OnEdge && across is >= 0 and <= 1)
                hits.Add(along);
        }
        return hits.Order();
    }

    private static bool OnBoundary(List<MapPoint> ring, MapPoint point) => Locate(ring, point) is not null;

    private static MapPoint At(MapPoint from, MapPoint to, double t) => new(from.Lat + (to.Lat - from.Lat) * t, from.Lon + (to.Lon - from.Lon) * t);

    private static MapPoint Inward(List<MapPoint> chord) => At(chord[0], chord[1], 0.5);

    private static (int Edge, double T)? Locate(List<MapPoint> ring, MapPoint point)
    {
        (int Edge, double T, double Off)? best = null;
        for (int i = 0; i < ring.Count; i++)
        {
            MapPoint a = ring[i], b = ring[(i + 1) % ring.Count];
            double lon = b.Lon - a.Lon, lat = b.Lat - a.Lat, length = lon * lon + lat * lat;
            if (length == 0)
                continue;
            double t = Math.Clamp(((point.Lon - a.Lon) * lon + (point.Lat - a.Lat) * lat) / length, 0, 1);
            double off = Math.Abs(point.Lon - (a.Lon + lon * t)) + Math.Abs(point.Lat - (a.Lat + lat * t));
            if (best is not { } known || off < known.Off)
                best = (i, t, off);
        }
        double scale = ring.Max(p => Math.Max(Math.Abs(p.Lon), Math.Abs(p.Lat))) + 1;
        return best is { } found && found.Off <= 1e-9 * scale ? (found.Edge, found.T) : null;
    }

    private static List<MapPoint>[]? Split(List<MapPoint> piece, List<MapPoint> chord)
    {
        if (Locate(piece, chord[0]) is not { } start || Locate(piece, chord[^1]) is not { } end)
            return null;
        List<MapPoint> forward = [.. chord, .. Walk(piece, end, start)];
        List<MapPoint> back = [.. Enumerable.Reverse(chord), .. Walk(piece, start, end)];
        return Size(forward) > 0 && Size(back) > 0 ? [Tidy(forward), Tidy(back)] : null;
    }

    private static IEnumerable<MapPoint> Walk(List<MapPoint> ring, (int Edge, double T) from, (int Edge, double T) to)
    {
        int edge = from.Edge;
        if (edge == to.Edge && to.T > from.T)
            yield break;
        for (int step = 0; step < ring.Count; step++)
        {
            edge = (edge + 1) % ring.Count;
            yield return ring[edge];
            if (edge == to.Edge)
                yield break;
        }
    }

    private static List<MapPoint> Tidy(List<MapPoint> ring)
    {
        List<MapPoint> tidy = [];
        foreach (MapPoint point in ring)
        {
            if (tidy.Count == 0 || !Same(tidy[^1], point))
                tidy.Add(point);
        }
        if (tidy.Count > 1 && Same(tidy[0], tidy[^1]))
            tidy.RemoveAt(tidy.Count - 1);
        return tidy;
    }

    private static bool Same(MapPoint a, MapPoint b) => Math.Abs(a.Lat - b.Lat) < 1e-12 && Math.Abs(a.Lon - b.Lon) < 1e-12;

    private static void Splice(this List<List<MapPoint>> pieces, int index, List<MapPoint>[] halves)
    {
        pieces.RemoveAt(index);
        pieces.InsertRange(index, halves);
    }
}

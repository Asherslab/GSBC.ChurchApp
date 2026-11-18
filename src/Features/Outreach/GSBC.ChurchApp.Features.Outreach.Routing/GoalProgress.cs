namespace GSBC.ChurchApp.Features.Outreach.Routing;

public readonly record struct GoalProgress(int Letterboxes, int Done)
{
    public double Share => Letterboxes == 0 ? 0 : Done / (double)Letterboxes;

    public static GoalProgress operator +(GoalProgress a, GoalProgress b) => new(a.Letterboxes + b.Letterboxes, a.Done + b.Done);

    public static GoalProgress Of(StreetGraph graph, IReadOnlyList<GeoPoint> area, DateOnly since, IEnumerable<CoveredStretch> covered, OutreachMarks? marks = null)
    {
        if (area.Count < 3)
            return default;
        Openness open = new(new WalkNetwork(graph), [], since, RouteSettings.Defaults, WalkKind.Letterbox, marks);
        Flat[] polygon = area.Select(graph.Projection.ToFlat).ToArray();
        Flat coreLow = graph.Projection.ToFlat(new GeoPoint(graph.Region.Core.South, graph.Region.Core.West));
        Flat coreHigh = graph.Projection.ToFlat(new GeoPoint(graph.Region.Core.North, graph.Region.Core.East));
        Flat low = new(Math.Max(coreLow.X, polygon.Min(p => p.X)), Math.Max(coreLow.Y, polygon.Min(p => p.Y)));
        Flat high = new(Math.Min(coreHigh.X, polygon.Max(p => p.X)), Math.Min(coreHigh.Y, polygon.Max(p => p.Y)));
        if (low.X > high.X || low.Y > high.Y)
            return default;

        bool[] counted = new bool[graph.LetterboxCount];
        int letterboxes = 0;
        foreach (int street in graph.Index.StreetsIn(low, high))
        {
            if (!graph.Street(street).CanDeliver || open.IsExcludedStreet(street))
                continue;
            for (int side = 0; side < 2; side++)
            {
                LetterboxRange range = graph.Letterboxes(street, (Side)side);
                for (int b = range.Start; b < range.End; b++)
                {
                    Flat at = graph.PointAt(street, graph.LetterboxAlong(b));
                    if (open.State(b) != LetterboxState.Open || at.X < low.X || at.X >= high.X || at.Y < low.Y || at.Y >= high.Y || !Geometry.Inside(polygon, at))
                        continue;
                    counted[b] = true;
                    letterboxes++;
                }
            }
        }

        int done = 0;
        foreach (CoveredStretch stretch in covered)
        {
            if (stretch.Walked < since || stretch.Stretch.Street < 0 || stretch.Stretch.Street >= graph.StreetCount)
                continue;
            LetterboxRange range = graph.Between(stretch.Stretch.Street, stretch.Stretch.Side, stretch.Stretch.From, stretch.Stretch.To);
            for (int b = range.Start; b < range.End; b++)
            {
                if (!counted[b])
                    continue;
                counted[b] = false;
                done++;
            }
        }
        return new GoalProgress(letterboxes, done);
    }
}

using GSBC.ChurchApp.Features.Outreach.Contracts;
using GSBC.ChurchApp.Features.Outreach.Routing;
using GSBC.ChurchApp.Platform.Common;
using GSBC.ChurchApp.Platform.Ui.Maps;
using RoutingCovered = GSBC.ChurchApp.Features.Outreach.Routing.CoveredStretch;

namespace GSBC.ChurchApp.Features.Outreach.Client.Phone;

public readonly record struct LetterboxTally(int Letterboxes, int Done)
{
    public double Share => Letterboxes == 0 ? 0 : Done / (double)Letterboxes;

    public static LetterboxTally operator +(LetterboxTally a, LetterboxTally b) => new(a.Letterboxes + b.Letterboxes, a.Done + b.Done);
}

public sealed record StreetDone(MapPoint Middle, LetterboxTally Tally);

public sealed record CoverageMap(IReadOnlyList<MapLine> Lines, IReadOnlyList<StreetDone> Streets)
{
    public LetterboxTally In(MapFrame frame)
    {
        LetterboxTally sum = default;
        foreach (StreetDone street in Streets)
            if (street.Middle.Lat >= frame.South && street.Middle.Lat <= frame.North && street.Middle.Lon >= frame.West && street.Middle.Lon <= frame.East)
                sum += street.Tally;
        return sum;
    }
}

public sealed record GoalStreets(IReadOnlyList<MapLine> Done, IReadOnlyList<MapLine> ToDo, MapArea Area, MapFrame Frame);

public static class PhoneCoverage
{
    public static CoverageMap Build(StreetGraph graph, IEnumerable<StreetCoverage> coverage, IReadOnlyCollection<string> campaigns, OutreachMarks marks,
        int restDays, DateOnly today)
    {
        restDays = Math.Max(1, restDays);
        DateOnly oldest = today.AddDays(-restDays);
        List<RoutingCovered> covered = [.. Covered(graph, coverage.Where(street => campaigns.Contains(street.Campaign))).Where(stretch => stretch.Walked > oldest)];
        Openness open = Deliverable(graph, marks, today);
        bool[] done = DoneLetterboxes(graph, covered);

        List<StreetDone> streets = [];
        for (int street = 0; street < graph.StreetCount; street++)
        {
            if (!graph.Street(street).CanDeliver || open.IsExcludedStreet(street))
                continue;
            LetterboxTally tally = default;
            for (int side = 0; side < 2; side++)
            {
                LetterboxRange range = graph.Letterboxes(street, (Side)side);
                for (int box = range.Start; box < range.End; box++)
                    if (open.State(box) == LetterboxState.Open)
                        tally += new LetterboxTally(1, done[box] ? 1 : 0);
            }
            if (tally.Letterboxes > 0)
                streets.Add(new StreetDone(Point(graph.Projection.ToGeo(graph.PointAt(street, Middle))), tally));
        }

        List<MapLine> lines =
        [
            .. covered.OrderBy(stretch => stretch.Walked).Select(stretch => new MapLine(SideShape.Of(graph, stretch.Stretch), MapLineStyle.Covered,
                Age: Math.Clamp((today.DayNumber - stretch.Walked.DayNumber) / (double)restDays, 0, 1))),
        ];
        return new CoverageMap(lines, streets);
    }

    public static GoalStreets? ForGoal(StreetGraph graph, Goal goal, IEnumerable<StreetCoverage> coverage, OutreachMarks marks, int restDays, DateOnly today)
    {
        if (!GoalChoice.HasArea(goal))
            return null;
        DateOnly since = OutreachRules.DateOf(goal.StartsOn) ?? today;
        IEnumerable<StreetCoverage> counted = goal.Campaign.Length == 0 ? coverage : coverage.Where(street => street.Campaign == goal.Campaign);
        List<RoutingCovered> doneSince = [.. Covered(graph, counted).Where(stretch => stretch.Walked >= since)];
        bool[] done = DoneLetterboxes(graph, doneSince);
        Openness open = Deliverable(graph, marks, today);
        Flat[] polygon = [.. goal.Area.Select(point => graph.Projection.ToFlat(EngineInputs.Point(point)))];

        List<MapLine> toDo = [];
        for (int street = 0; street < graph.StreetCount; street++)
        {
            if (!graph.Street(street).CanDeliver || open.IsExcludedStreet(street))
                continue;
            for (int side = 0; side < 2; side++)
            {
                LetterboxRange range = graph.Letterboxes(street, (Side)side);
                double? from = null, to = null;
                for (int box = range.Start; box <= range.End; box++)
                {
                    bool wanted = box < range.End && open.State(box) == LetterboxState.Open && !done[box]
                                  && Geometry.Inside(polygon, graph.PointAt(street, graph.LetterboxAlong(box)));
                    if (wanted)
                    {
                        from ??= graph.LetterboxAlong(box);
                        to = graph.LetterboxAlong(box);
                        continue;
                    }
                    if (from is { } start && to is { } end)
                        toDo.Add(new MapLine(SideShape.Of(graph, Padded(graph, street, (Side)side, start, end)), MapLineStyle.ToDo));
                    (from, to) = (null, null);
                }
            }
        }
        List<MapPoint> area = [.. goal.Area.Select(point => new MapPoint(point.Lat, point.Lng))];
        List<MapLine> doneLines =
        [
            .. doneSince.Where(stretch => Geometry.Inside(polygon, graph.PointAt(stretch.Stretch.Street, (stretch.Stretch.From + stretch.Stretch.To) / 2)))
                .OrderBy(stretch => stretch.Walked).Select(stretch => new MapLine(SideShape.Of(graph, stretch.Stretch), MapLineStyle.Covered,
                Age: Math.Min(GoalDoneAge, Math.Max(0, today.DayNumber - stretch.Walked.DayNumber) / (double)Math.Max(1, restDays)))),
        ];
        return new GoalStreets(doneLines, toDo, new MapArea(area, Dashed: true, Outline: true), MapFrame.Around(area, 24));
    }

    private const double GoalDoneAge = 0.6;
    private const double Middle = 0.5;

    private static SideStretch Padded(StreetGraph graph, int street, Side side, double from, double to)
    {
        double pad = 4 / Math.Max(1, graph.Street(street).Length);
        return new SideStretch(street, side, Math.Max(0, from - pad), Math.Min(1, to + pad));
    }

    private static Openness Deliverable(StreetGraph graph, OutreachMarks marks, DateOnly today) =>
        new(new WalkNetwork(graph), [], today, RouteSettings.Defaults, WalkKind.Letterbox, marks);

    private static bool[] DoneLetterboxes(StreetGraph graph, IEnumerable<RoutingCovered> covered)
    {
        bool[] done = new bool[graph.LetterboxCount];
        foreach (RoutingCovered stretch in covered)
        {
            LetterboxRange range = graph.Between(stretch.Stretch.Street, stretch.Stretch.Side, stretch.Stretch.From, stretch.Stretch.To);
            for (int box = range.Start; box < range.End; box++)
                done[box] = true;
        }
        return done;
    }

    private static IEnumerable<RoutingCovered> Covered(StreetGraph graph, IEnumerable<StreetCoverage> streets) =>
        streets.SelectMany(street => street.Stretches.Select(covered => (street.Street, Covered: covered)))
            .Select(pair => StreetKey.TryParse(pair.Street, out StreetKey key) && EngineInputs.SideStretch(graph, key, pair.Covered) is { } side
                ? new RoutingCovered(side, ChurchTime.DayOf(pair.Covered.At))
                : (RoutingCovered?)null)
            .OfType<RoutingCovered>();

    private static MapPoint Point(Routing.GeoPoint point) => new(point.Lat, point.Lon);
}

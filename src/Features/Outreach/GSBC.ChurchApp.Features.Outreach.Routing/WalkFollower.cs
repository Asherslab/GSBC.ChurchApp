namespace GSBC.ChurchApp.Features.Outreach.Routing;

public readonly record struct GpsFix(DateTimeOffset At, GeoPoint Point, double Accuracy);

public sealed record FollowerSettings
{
    public static FollowerSettings Defaults { get; } = new();

    public double WorstAccuracyMetres { get; init; } = 40;

    public double SampleSpacingMetres { get; init; } = 5;

    public double StraightGapMetres { get; init; } = 50;

    public double LongestGapMetres { get; init; } = 600;

    public double FastestMetresPerSecond { get; init; } = 2.5;

    public double CrossingMetres { get; init; } = 14;

    public double SideEvidenceMetres { get; init; } = 4;

    public double EndToleranceMetres { get; init; } = 6;

    public double TurnBackMetres { get; init; } = 12;

    public double SpeedWindowSeconds { get; init; } = 30;

    public double ShortestDriveMetres { get; init; } = 100;

    public double SmoothingSeconds { get; init; } = 10;

    public double MovedMetres { get; init; } = 8;

    public double HandOverLeadSeconds { get; init; } = 60;
}

public readonly record struct DrivenStretch(DateTimeOffset From, DateTimeOffset To, double Metres);

public sealed record SeenStreet(string Name, IReadOnlyList<SideStretch> Sides, int Letterboxes);

public sealed class WalkFollower(StreetGraph graph, FollowerSettings? settings = null)
{
    private const int BreakStreet = -2;
    private const double MinSigmaMetres = 8;
    private const double SearchFactor = 2.5;
    private const double MinSearchMetres = 20;
    private const double MaxSearchMetres = 60;
    private const double StayBonus = 1.5;
    private const double JumpPenalty = 4;
    private const double HeadingPenalty = 2.5;
    private const double HeadingWindowMetres = 12;
    private const double CornerMetres = 10;
    private const double DetourFactor = 1.6;
    private const double DetourSlackMetres = 60;
    private const double Unjoined = -1;

    private readonly FollowerSettings _settings = settings ?? FollowerSettings.Defaults;
    private readonly List<GpsFix> _fixes = [];
    private readonly List<SideStretch> _skipped = [];
    private readonly List<(DateTimeOffset At, bool On)> _switches = [];
    private IReadOnlyList<SideStretch>? _covered;
    private Dictionary<(int, Side), int> _firstSeen = [];
    private List<DrivenStretch> _driven = [];
    private WalkNetwork? _network;
    private DateTimeOffset _countFrom = DateTimeOffset.MinValue;
    private double[] _joins = [];
    private double _walked;
    private double _letterboxed;

    private readonly record struct Sample(Flat Point, double Accuracy, bool Inferred, DateTimeOffset At, bool Letterboxing, int Street = -1, double Along = 0, double Offset = 0);

    public IReadOnlyList<GpsFix> Fixes => _fixes;

    public bool Letterboxing => _switches.Count == 0 || _switches[^1].On;

    public double WalkedMetres
    {
        get
        {
            _ = Covered;
            return _walked;
        }
    }

    public double LetterboxingMetres
    {
        get
        {
            _ = Covered;
            return _letterboxed;
        }
    }

    public IReadOnlyList<DrivenStretch> Driven
    {
        get
        {
            _ = Covered;
            return _driven;
        }
    }

    public double DrivenMetres => Driven.Sum(d => d.Metres);

    public void Add(GpsFix fix)
    {
        if (fix.Accuracy > _settings.WorstAccuracyMetres || _fixes.Count > 0 && fix.At < _fixes[^1].At)
            return;
        _fixes.Add(fix);
        _covered = null;
    }

    public void SetLetterboxing(bool on, DateTimeOffset at)
    {
        if (on == Letterboxing)
            return;
        _switches.Add((at, on));
        _covered = null;
    }

    public WalkFollower HandOver(StreetGraph next, DateTimeOffset at)
    {
        WalkFollower follower = new(next, _settings) { _countFrom = at };
        follower._switches.AddRange(_switches);
        foreach (SideStretch skipped in _skipped)
        {
            if (StretchKey.Of(graph, skipped).In(next) is { } there)
                follower._skipped.Add(there);
        }
        DateTimeOffset lead = at.AddSeconds(-_settings.HandOverLeadSeconds);
        follower._fixes.AddRange(_fixes.Where(fix => fix.At >= lead));
        return follower;
    }

    public IReadOnlyList<SeenStreet> Seen(OutreachMarks? marks = null)
    {
        marks ??= OutreachMarks.None;
        List<SeenStreet> seen = [];
        foreach (IGrouping<string, SideStretch> street in Covered
                     .OrderBy(c => _firstSeen.GetValueOrDefault((c.Street, c.Side), int.MaxValue))
                     .GroupBy(c => graph.Street(c.Street).Name))
        {
            int letterboxes = 0;
            foreach (SideStretch side in street)
            {
                LetterboxRange range = graph.Between(side.Street, side.Side, side.From, side.To);
                for (int b = range.Start; b < range.End; b++)
                    letterboxes += Counts(b, marks) ? 1 : 0;
            }
            seen.Add(new SeenStreet(street.Key, street.ToList(), letterboxes));
        }
        return seen;
    }

    private bool Counts(int letterbox, OutreachMarks marks)
    {
        uint key = graph.LetterboxAddressKey(letterbox);
        return graph.LetterboxKindOf(letterbox).IsHome()
               && (key == 0 || !marks.NoJunkMail.Contains(key) && !marks.Hostile.Contains(key) && !marks.Excluded.Contains(key));
    }

    private bool LetterboxingAt(DateTimeOffset at)
    {
        bool on = true;
        foreach ((DateTimeOffset switched, bool to) in _switches)
        {
            if (switched > at)
                break;
            on = to;
        }
        return on;
    }

    public void Skip(SideStretch stretch)
    {
        _skipped.Add(stretch);
        _covered = null;
    }

    public StreetPosition? Where()
    {
        if (_fixes.Count == 0)
            return null;
        return graph.Index.Nearest(graph.Projection.ToFlat(_fixes[^1].Point), Math.Clamp(_fixes[^1].Accuracy * SearchFactor, MinSearchMetres, MaxSearchMetres), s => !graph.Street(s).Kind.IsMainRoad());
    }

    public IReadOnlyList<SideStretch> Covered => _covered ??= Follow();

    public double ShareDone(IEnumerable<SideStretch> sides)
    {
        int total = 0, done = 0;
        foreach (SideStretch side in sides)
        {
            LetterboxRange range = graph.Between(side.Street, side.Side, side.From, side.To);
            for (int b = range.Start; b < range.End; b++)
            {
                if (!graph.LetterboxKindOf(b).IsHome())
                    continue;
                total++;
                double along = graph.LetterboxAlong(b);
                done += Covered.Any(c => c.Street == side.Street && c.Side == side.Side && along >= c.From && along <= c.To) ? 1 : 0;
            }
        }
        return total == 0 ? 0 : done / (double)total;
    }

    private IReadOnlyList<SideStretch> Follow()
    {
        List<Sample> samples = Densify();
        Measure();
        List<Sample> matched = Match(samples);
        for (int i = 0; i < matched.Count; i++)
        {
            if (!matched[i].Letterboxing && !IsBreak(matched[i]))
                matched[i] = matched[i] with { Street = -1 };
        }
        List<SideStretch> found = [];
        int start = 0;
        for (int i = 1; i <= matched.Count; i++)
        {
            if (i < matched.Count && matched[i].Street == matched[start].Street)
                continue;
            if (matched[start].Street >= 0)
                found.AddRange(Runs(matched.GetRange(start, i - start)));
            start = i;
        }
        _firstSeen = [];
        for (int i = 0; i < found.Count; i++)
            _firstSeen.TryAdd((found[i].Street, found[i].Side), i);
        return Subtract(Merge(found.Where(s => graph.Street(s.Street).CanDeliver)), _skipped);
    }

    private static bool IsBreak(Sample sample) => sample.Street == BreakStreet;

    private List<Sample> Densify()
    {
        bool[] driven = DrivenPairs();
        _driven = [];
        _joins = new double[_fixes.Count];
        List<Sample> samples = [];
        for (int i = 0; i < _fixes.Count; i++)
        {
            Flat point = graph.Projection.ToFlat(_fixes[i].Point);
            bool letterboxing = LetterboxingAt(_fixes[i].At);
            if (i > 0)
            {
                Flat before = graph.Projection.ToFlat(_fixes[i - 1].Point);
                double gap = Flat.Distance(before, point);
                double seconds = Math.Max((_fixes[i].At - _fixes[i - 1].At).TotalSeconds, 1);
                if (driven[i])
                {
                    _joins[i] = Unjoined;
                    samples.Add(new Sample(default, 0, true, _fixes[i].At, letterboxing, BreakStreet));
                    if (_fixes[i].At > _countFrom)
                        AddDriven(_fixes[i - 1].At, _fixes[i].At, gap);
                }
                else if (gap > _settings.StraightGapMetres)
                {
                    if (gap <= _settings.LongestGapMetres && Bridge(before, point, seconds, _fixes[i].At, letterboxing) is { } bridge)
                    {
                        samples.AddRange(bridge);
                        _joins[i] = bridge.Zip(bridge.Skip(1), (a, b) => Flat.Distance(a.Point, b.Point)).Sum();
                    }
                    else
                    {
                        _joins[i] = Unjoined;
                        samples.Add(new Sample(default, 0, true, _fixes[i].At, letterboxing, BreakStreet));
                    }
                }
                else
                {
                    int steps = (int)(gap / _settings.SampleSpacingMetres);
                    for (int k = 1; k < steps; k++)
                    {
                        double share = k / (double)steps;
                        samples.Add(new Sample(before + (point - before) * share, _fixes[i].Accuracy, true, _fixes[i - 1].At + (_fixes[i].At - _fixes[i - 1].At) * share, letterboxing));
                    }
                }
            }
            samples.Add(new Sample(point, _fixes[i].Accuracy, false, _fixes[i].At, letterboxing));
        }
        return samples;
    }

    private void Measure()
    {
        _walked = 0;
        _letterboxed = 0;
        Flat[] smoothed = Smoothed();
        int anchor = 0;
        for (int i = 1; i <= _fixes.Count; i++)
        {
            bool runEnds = i == _fixes.Count || _joins[i] != 0;
            if (!runEnds && Flat.Distance(smoothed[anchor], smoothed[i]) < _settings.MovedMetres)
                continue;
            int to = runEnds ? i - 1 : i;
            Count(to, Flat.Distance(smoothed[anchor], smoothed[to]));
            if (i < _fixes.Count && _joins[i] > 0)
                Count(i, _joins[i]);
            anchor = i;
        }
    }

    private void Count(int fix, double metres)
    {
        if (_fixes[fix].At <= _countFrom)
            return;
        _walked += metres;
        _letterboxed += LetterboxingAt(_fixes[fix].At) ? metres : 0;
    }

    private Flat[] Smoothed()
    {
        Flat[] raw = _fixes.Select(fix => graph.Projection.ToFlat(fix.Point)).ToArray();
        Flat[] smoothed = new Flat[raw.Length];
        int runStart = 0;
        while (runStart < raw.Length)
        {
            int runEnd = runStart;
            while (runEnd + 1 < raw.Length && _joins[runEnd + 1] == 0)
                runEnd++;
            for (int i = runStart; i <= runEnd; i++)
            {
                double half = Math.Min(_settings.SmoothingSeconds / 2,
                    Math.Min((_fixes[i].At - _fixes[runStart].At).TotalSeconds, (_fixes[runEnd].At - _fixes[i].At).TotalSeconds));
                Flat sum = raw[i];
                int count = 1;
                for (int j = i - 1; j >= runStart && (_fixes[i].At - _fixes[j].At).TotalSeconds <= half; j--, count++)
                    sum += raw[j];
                for (int j = i + 1; j <= runEnd && (_fixes[j].At - _fixes[i].At).TotalSeconds <= half; j++, count++)
                    sum += raw[j];
                smoothed[i] = sum * (1.0 / count);
            }
            runStart = runEnd + 1;
        }
        return smoothed;
    }

    private bool[] DrivenPairs()
    {
        bool[] driven = new bool[_fixes.Count];
        double half = _settings.SpeedWindowSeconds / 2;
        int first = 0, last = 0;
        for (int i = 1; i < _fixes.Count; i++)
        {
            if (Speed(i - 1, i) <= _settings.FastestMetresPerSecond)
                continue;
            DateTimeOffset middle = _fixes[i - 1].At + (_fixes[i].At - _fixes[i - 1].At) / 2;
            while (first < i - 1 && _fixes[first + 1].At <= middle.AddSeconds(-half))
                first++;
            last = Math.Max(last, i);
            while (last + 1 < _fixes.Count && _fixes[last + 1].At <= middle.AddSeconds(half))
                last++;
            driven[i] = Speed(Math.Min(first, i - 1), last) > _settings.FastestMetresPerSecond;
        }
        int lastDriven = -1;
        for (int i = 1; i < driven.Length; i++)
        {
            if (!driven[i])
                continue;
            if (lastDriven >= 0 && (_fixes[i - 1].At - _fixes[lastDriven].At).TotalSeconds < _settings.SpeedWindowSeconds)
                Array.Fill(driven, true, lastDriven + 1, i - lastDriven - 1);
            lastDriven = i;
        }
        for (int from = 1; from < driven.Length; from++)
        {
            if (!driven[from])
                continue;
            int to = from;
            double metres = 0;
            for (; to < driven.Length && driven[to]; to++)
                metres += graph.Projection.Distance(_fixes[to - 1].Point, _fixes[to].Point);
            if (metres < _settings.ShortestDriveMetres)
                Array.Fill(driven, false, from, to - from);
            from = to;
        }
        return driven;
    }

    private double Speed(int from, int to)
    {
        double seconds = Math.Max((_fixes[to].At - _fixes[from].At).TotalSeconds, 1);
        return graph.Projection.Distance(_fixes[from].Point, _fixes[to].Point) / seconds;
    }

    private void AddDriven(DateTimeOffset from, DateTimeOffset to, double metres)
    {
        if (_driven.Count > 0 && _driven[^1].To == from)
            _driven[^1] = _driven[^1] with { To = to, Metres = _driven[^1].Metres + metres };
        else
            _driven.Add(new DrivenStretch(from, to, metres));
    }

    private List<Sample>? Bridge(Flat from, Flat to, double seconds, DateTimeOffset at, bool letterboxing)
    {
        if (graph.Index.Nearest(from, MaxSearchMetres) is not { } a || graph.Index.Nearest(to, MaxSearchMetres) is not { } b)
            return null;
        List<(int Street, double From, double To)> route = Route(a, b);
        double metres = route.Sum(r => Math.Abs(r.To - r.From) * graph.Street(r.Street).Length);
        double straight = Flat.Distance(from, to);
        if (route.Count == 0 && a.Street != b.Street || metres > straight * DetourFactor + DetourSlackMetres || metres > seconds * _settings.FastestMetresPerSecond + DetourSlackMetres)
            return null;
        List<Sample> bridge = [];
        foreach ((int street, double start, double end) in route)
        {
            double length = Math.Abs(end - start) * graph.Street(street).Length;
            int steps = Math.Max(1, (int)(length / _settings.SampleSpacingMetres));
            for (int k = 0; k <= steps; k++)
            {
                double along = start + (end - start) * k / steps;
                bridge.Add(new Sample(graph.PointAt(street, along), MinSigmaMetres, true, at, letterboxing, street, along));
            }
        }
        return bridge;
    }

    private List<(int Street, double From, double To)> Route(StreetPosition a, StreetPosition b)
    {
        if (a.Street == b.Street)
            return [(a.Street, a.Along, b.Along)];
        WalkNetwork network = _network ??= new WalkNetwork(graph);
        Paths paths = new(network);
        int from = network.NodeAt(a.Street, a.Along), to = network.NodeAt(b.Street, b.Along);
        List<int> path = paths.Shortest([from], node => node == to, _settings.LongestGapMetres * DetourFactor, network.CutsOf([network.PieceOf(a.Street, a.Along, 1), network.PieceOf(b.Street, b.Along, 1)]));
        List<(int, double, double)> route = [];
        int at = from;
        foreach (int piece in path)
        {
            Piece p = network[piece];
            bool forward = p.U == at;
            route.Add((p.Street, forward ? p.From : p.To, forward ? p.To : p.From));
            at = network.Other(piece, at);
        }
        return route;
    }

    private List<Sample> Match(List<Sample> samples)
    {
        List<Sample> matched = new(samples.Count);
        int previous = -1;
        for (int i = 0; i < samples.Count; i++)
        {
            Sample sample = samples[i];
            if (IsBreak(sample))
            {
                matched.Add(sample);
                previous = -1;
                continue;
            }
            if (sample.Street >= 0)
            {
                matched.Add(sample);
                previous = sample.Street;
                continue;
            }
            double sigma = Math.Max(sample.Accuracy, MinSigmaMetres);
            double radius = Math.Clamp(sigma * SearchFactor, MinSearchMetres, MaxSearchMetres);
            double? heading = Heading(samples, i);
            double best = double.MaxValue;
            StreetPosition chosen = default;
            foreach (int street in graph.Index.StreetsNear(sample.Point, radius))
            {
                StreetPosition position = graph.Project(street, sample.Point);
                if (position.Distance > radius)
                    continue;
                double cost = position.Distance * position.Distance / (2 * sigma * sigma);
                if (heading is { } walking && position.Along is > 0.001 and < 0.999)
                {
                    double sine = Math.Sin(walking - graph.HeadingAt(street, position.Along));
                    cost += HeadingPenalty * sine * sine;
                }
                if (previous >= 0 && street != previous)
                    cost += Joined(previous, street) ? StayBonus : JumpPenalty;
                if (cost < best)
                    (best, chosen) = (cost, position);
            }
            matched.Add(best < double.MaxValue ? sample with { Street = chosen.Street, Along = chosen.Along, Offset = chosen.Offset } : sample with { Street = -1 });
            previous = best < double.MaxValue ? chosen.Street : previous;
        }
        return matched;
    }

    private double? Heading(List<Sample> samples, int i)
    {
        int back = i, ahead = i;
        while (back > 0 && !IsBreak(samples[back - 1]) && Flat.Distance(samples[back - 1].Point, samples[i].Point) < HeadingWindowMetres)
            back--;
        while (ahead < samples.Count - 1 && !IsBreak(samples[ahead + 1]) && Flat.Distance(samples[ahead + 1].Point, samples[i].Point) < HeadingWindowMetres)
            ahead++;
        Flat move = samples[ahead].Point - samples[back].Point;
        return move.Length < HeadingWindowMetres / 2 ? null : move.Bearing;
    }

    private bool Joined(int a, int b)
    {
        ref readonly StreetInfo x = ref graph.Street(a);
        ref readonly StreetInfo y = ref graph.Street(b);
        return x.U == y.U || x.U == y.V || x.V == y.U || x.V == y.V;
    }

    private IEnumerable<SideStretch> Runs(List<Sample> run)
    {
        double length = graph.Street(run[0].Street).Length;
        int start = 0, direction = 0, extremeAt = 0;
        double extreme = run[0].Along;
        for (int i = 1; i < run.Count; i++)
        {
            double along = run[i].Along;
            if (direction == 0)
            {
                double moved = (along - run[start].Along) * length;
                if (Math.Abs(moved) > _settings.TurnBackMetres)
                    (direction, extreme, extremeAt) = (Math.Sign(moved), along, i);
                continue;
            }
            if (direction > 0 ? along >= extreme : along <= extreme)
            {
                (extreme, extremeAt) = (along, i);
                continue;
            }
            if (Math.Abs(along - extreme) * length <= _settings.TurnBackMetres)
                continue;
            if (Stretch(run.GetRange(start, extremeAt - start + 1), direction) is { } stretch)
                yield return stretch;
            (start, direction, extreme, extremeAt) = (extremeAt, -direction, along, i);
        }
        if (Stretch(run.GetRange(start, run.Count - start), direction) is { } last)
            yield return last;
    }

    private SideStretch? Stretch(List<Sample> part, int direction)
    {
        int street = part[0].Street;
        double length = graph.Street(street).Length;
        double low = part.Min(s => s.Along), high = part.Max(s => s.Along);
        if ((high - low) * length < Math.Min(_settings.CrossingMetres, length * 0.5))
            return null;
        double cornerShare = length <= 0 ? 0 : CornerMetres / length;
        List<double> offsets = part.Where(s => !s.Inferred && s.Along > cornerShare && s.Along < 1 - cornerShare).Select(s => s.Offset).ToList();
        double offset = offsets.Count >= 3 ? offsets.Average() : 0;
        Side side = Math.Abs(offset) >= _settings.SideEvidenceMetres ? offset > 0 ? Side.Left : Side.Right
            : direction >= 0 ? Side.Left : Side.Right;
        double tolerance = length <= 0 ? 0 : _settings.EndToleranceMetres / length;
        double from = low - tolerance, to = high + tolerance;
        from = from * length <= RouteDraft.SnapToCornerMetres ? 0 : from;
        to = (1 - to) * length <= RouteDraft.SnapToCornerMetres ? 1 : to;
        return new SideStretch(street, side, Math.Clamp(from, 0, 1), Math.Clamp(to, 0, 1));
    }

    private static List<SideStretch> Merge(IEnumerable<SideStretch> stretches)
    {
        List<SideStretch> merged = [];
        foreach (IGrouping<(int, Side), SideStretch> group in stretches.GroupBy(s => (s.Street, s.Side)).OrderBy(g => g.Key))
        {
            SideStretch? pending = null;
            foreach (SideStretch stretch in group.OrderBy(s => s.From))
            {
                if (pending is { } current && stretch.From <= current.To)
                {
                    pending = current with { To = Math.Max(current.To, stretch.To) };
                    continue;
                }
                if (pending is { } done)
                    merged.Add(done);
                pending = stretch;
            }
            if (pending is { } last)
                merged.Add(last);
        }
        return merged;
    }

    private static List<SideStretch> Subtract(List<SideStretch> stretches, List<SideStretch> removed)
    {
        foreach (SideStretch cut in removed)
        {
            stretches = stretches.SelectMany(s => s.Street != cut.Street || s.Side != cut.Side || s.To <= cut.From || s.From >= cut.To
                ? [s]
                : new[] { s with { To = cut.From }, s with { From = cut.To } }.Where(p => p.To > p.From)).ToList();
        }
        return stretches;
    }
}

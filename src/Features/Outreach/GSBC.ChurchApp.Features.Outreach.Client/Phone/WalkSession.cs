using System.Text.Json;
using GSBC.ChurchApp.Features.Outreach.Contracts;
using GSBC.ChurchApp.Features.Outreach.Maps.Contracts;
using GSBC.ChurchApp.Features.Outreach.Routing;
using GSBC.ChurchApp.Platform.Client.Location;
using GSBC.ChurchApp.Platform.Client.Outbox;
using GSBC.ChurchApp.Platform.Client.Preferences;
using RoutingPoint = GSBC.ChurchApp.Features.Outreach.Routing.GeoPoint;
using RecordStretch = GSBC.ChurchApp.Features.Outreach.Contracts.Stretch;

namespace GSBC.ChurchApp.Features.Outreach.Client.Phone;

public sealed record WalkStart(
    string Name,
    IReadOnlyList<string> Campaigns,
    WalkMode Mode,
    OutreachRegion Region,
    RouteSummary? Summary,
    string DayId = "",
    string RouteId = "",
    bool WithPartner = false,
    bool Letterboxing = true,
    string Resumes = "")
{
    public static WalkStart JustWalk(IReadOnlyList<string> campaigns, OutreachRegion region, bool letterboxing) =>
        new(OutreachPhoneWords.JustWalkName, campaigns, WalkMode.Letterbox, region, null, Letterboxing: letterboxing);
}

public sealed record StepProgress(int Index, SavedStep Step, int Done, double Share);

public sealed record WalkProgress(
    IReadOnlyList<StepProgress> Steps,
    int Current,
    int LetterboxesDone,
    int Metres,
    TimeSpan Elapsed,
    RoutingPoint? You,
    double Accuracy,
    bool HasFixes,
    string Street = "",
    int DrivenMetres = 0)
{
    public StepProgress? Now => Current >= 0 && Current < Steps.Count ? Steps[Current] : null;

    public StepProgress? Next => Steps.Skip(Current + 1).FirstOrDefault(step => step.Step.Delivers);
}

public sealed record SeenOnWalk(int Index, string Region, SeenStreet Street);

public enum NearestBox
{
    Found,
    NoFix,
    TooFar,
}

public sealed class WalkSession(
    ILocationSession location,
    IOutbox outbox,
    ILocalPreferences preferences,
    RegionMaps regions,
    OutreachStore store,
    TimeProvider time)
{
    public const double StepDoneShare = 0.9;
    private const string StateKey = "outreach.walk";
    private const string HistoryKey = "outreach.history";
    private const string Service = "/gsbc.outreach.Outreach/";
    private const string Purpose = "outreach-walk";
    private const int HistoryKept = 200;
    private const double NearestBoxMetres = 35;
    private const string SkippedPrefix = "skipped:";
    private static readonly TimeSpan SendEvery = TimeSpan.FromSeconds(90);
    private static readonly TimeSpan RecentFix = TimeSpan.FromMinutes(2);
    public static readonly TimeSpan LeftFor = TimeSpan.FromHours(1);

    private sealed record Leg(string RegionId, long RegionVersion, StreetGraph Graph, WalkFollower Follower);

    private readonly SemaphoreSlim _working = new(1, 1);
    private readonly List<Leg> _legs = [];
    private IReadOnlyList<OutreachRegion> _regions = [];
    private OutreachMarks _known = OutreachMarks.None;
    private WalkState? _state;
    private bool _loaded;
    private WalkProgress? _progress;

    public event Action? Changed;

    public WalkState? Current => _state;

    public WalkProgress? Progress => _progress;

    public WalkHistoryEntry? JustSaved { get; private set; }

    public StreetGraph? Graph => _legs.Count > 0 ? _legs[^1].Graph : null;

    private WalkFollower? Follower => _legs.Count > 0 ? _legs[^1].Follower : null;

    public IReadOnlyList<SeenOnWalk> Seen()
    {
        List<SeenOnWalk> seen = [];
        foreach (Leg leg in _legs)
            foreach (SeenStreet street in leg.Follower.Seen())
                seen.Add(new SeenOnWalk(seen.Count, leg.RegionId, street));
        return seen;
    }

    public IReadOnlyList<DrivenStretch> Driven() => [.. _legs.SelectMany(leg => leg.Follower.Driven).OrderBy(driven => driven.From)];

    public IReadOnlyList<GpsFix> Fixes() => [.. _legs.SelectMany(leg => leg.Follower.Fixes).DistinctBy(fix => fix.At).OrderBy(fix => fix.At)];

    public IReadOnlyList<(StreetGraph Graph, SideStretch Side)> CoveredSides() =>
        [.. _legs.SelectMany(leg => leg.Follower.Covered.Select(side => (leg.Graph, side)))];

    public async Task<WalkState?> LoadAsync()
    {
        if (_loaded)
            return _state;
        await _working.WaitAsync();
        try
        {
            if (!_loaded)
            {
                _state = await ReadStateAsync();
                _loaded = true;
                if (_state is not null)
                    await PrepareAsync(_state);
            }
        }
        finally
        {
            _working.Release();
        }
        if (_state is { Finished: false, Paused: false, Tracking: true } walking)
        {
            if (time.GetUtcNow() - await LastActiveAsync(walking) > LeftFor)
            {
                walking.Paused = true;
                await location.StopAsync();
                await SaveStateAsync();
            }
            else
                await location.StartAsync(Purpose);
        }
        return _state;
    }

    public async Task StartAsync(WalkStart start)
    {
        await LoadAsync();
        if (_state is { Finished: false })
            throw new InvalidOperationException("A walk is already on.");
        LocationFixes before = await location.FixesAsync(long.MaxValue);
        long from = await RecentFixAsync(before.Latest);
        DateTime startedAt = time.GetUtcNow().UtcDateTime;
        WalkState state = new()
        {
            WalkId = Guid.NewGuid().ToString(),
            StartedAt = startedAt,
            Campaigns = [.. start.Campaigns],
            Mode = start.Mode,
            DayId = start.DayId,
            RouteId = start.RouteId,
            Resumes = start.Resumes,
            Name = start.Name,
            RegionId = start.Region.Id,
            RegionVersion = start.Region.Version,
            PlannedMetres = (int)Math.Round(start.Summary?.Metres ?? 0),
            PlannedLetterboxes = start.Summary?.Letterboxes ?? 0,
            PlannedSeconds = (int)Math.Round(start.Summary?.Time.TotalSeconds ?? 0),
            Bundles = start.Summary?.BundlesToTake ?? 0,
            Steps = start.Summary is null ? [] : WalkState.StepsOf(start.Summary),
            Freeform = start.Summary is null,
            Letterboxing = start.Letterboxing,
            Switches = start.Letterboxing ? [] : [new SavedSwitch { At = startedAt, On = false }],
            FixFrom = from,
            FixLatest = from,
            WithPartner = start.WithPartner,
            LastSentAt = startedAt,
        };
        JustSaved = null;
        LocationStart started = await location.StartAsync(Purpose);
        state.Tracking = started == LocationStart.Running;
        await _working.WaitAsync();
        try
        {
            _state = state;
            _loaded = true;
            await PrepareAsync(state);
            await SendPieceAsync(state, ended: false, force: true);
            await SaveStateAsync();
        }
        finally
        {
            _working.Release();
        }
        Changed?.Invoke();
    }

    public async Task<bool> DrainAsync(DateTimeOffset? until = null)
    {
        if (_state is not { Finished: false } state || Follower is null)
            return false;
        int before = _progress?.Current ?? -1;
        bool moved;
        await _working.WaitAsync();
        try
        {
            LocationFixes fixes = await location.FixesAsync(state.FixLatest);
            List<LocationFix> fresh = [.. fixes.Fixes.Where(fix => fix.Seq > state.FixLatest && (until is null || fix.At <= until))];
            HashSet<string> notReady = [];
            foreach (LocationFix fix in fresh)
            {
                Follower!.Add(Gps(fix));
                if (state.Freeform)
                    await HandOverIfLeftAsync(state, fix, notReady);
            }
            moved = fresh.Count > 0;
            if (moved)
            {
                state.FixLatest = fresh.Max(fix => fix.Seq);
                _progress = Measure(state);
            }
            bool sent = (time.GetUtcNow().UtcDateTime - state.LastSentAt >= SendEvery || (_progress?.Current ?? -1) != before)
                        && await SendPieceAsync(state, ended: false, force: false);
            if (moved || sent)
                await SaveStateAsync();
        }
        finally
        {
            _working.Release();
        }
        if (moved)
            Changed?.Invoke();
        return (_progress?.Current ?? -1) != before && before >= 0;
    }

    public async Task SetLetterboxingAsync(bool on)
    {
        if (_state is not { Finished: false } state || state.Letterboxing == on)
            return;
        await DrainAsync();
        await _working.WaitAsync();
        try
        {
            await SendPieceAsync(state, ended: false, force: true);
            DateTime at = time.GetUtcNow().UtcDateTime;
            foreach (Leg leg in _legs)
                leg.Follower.SetLetterboxing(on, At(at));
            state.Switches.Add(new SavedSwitch { At = at, On = on });
            state.Letterboxing = on;
            _progress = Measure(state);
            await SaveStateAsync();
        }
        finally
        {
            _working.Release();
        }
        Changed?.Invoke();
    }

    public async Task HandedOutAsync()
    {
        if (_state is null)
            return;
        _state.Tracts++;
        await SaveStateAsync();
        Changed?.Invoke();
    }

    public async Task<bool> UnhandedOutAsync()
    {
        if (_state is null || _state.Tracts <= _state.SentTracts)
            return false;
        _state.Tracts--;
        await SaveStateAsync();
        Changed?.Invoke();
        return true;
    }

    public async Task SpokeAsync()
    {
        if (_state is null)
            return;
        _state.Conversations++;
        await SaveStateAsync();
        Changed?.Invoke();
    }

    public async Task<bool> UnspokeAsync()
    {
        if (_state is null || _state.Conversations <= _state.SentConversations)
            return false;
        _state.Conversations--;
        await SaveStateAsync();
        Changed?.Invoke();
        return true;
    }

    public async Task DoorAsync(DoorOutcomeKind outcome, string firstName, string contact, string note, bool consent)
    {
        if (_state is null || Graph is not { } graph)
            return;
        _state.Doors++;
        if (outcome is DoorOutcomeKind.Spoke or DoorOutcomeKind.FollowUp)
            _state.Conversations++;
        int? box = NearestLetterbox(out _);
        if (box is { } letterbox)
        {
            bool keeps = outcome == DoorOutcomeKind.FollowUp && consent;
            await outbox.EnqueueAsync(Service + "Door", new DoorOutcome
            {
                Id = Guid.NewGuid().ToString(),
                WalkId = _state.WalkId,
                Campaign = DoorCampaign,
                Address = EngineInputs.Address(graph, _state.CurrentRegionId, letterbox),
                Outcome = outcome,
                Consent = keeps,
                FirstName = keeps ? OutreachRules.Clip(firstName, OutreachRules.LongestFirstName) : "",
                Contact = keeps ? OutreachRules.Clip(contact, OutreachRules.LongestContact) : "",
                Note = keeps ? OutreachRules.Clip(note, OutreachRules.LongestNote) : "",
                At = time.GetUtcNow().UtcDateTime,
            }, OutreachContractsModel.Instance);
        }
        await SaveStateAsync();
        Changed?.Invoke();
    }

    public string DoorCampaign => _state?.Campaigns.FirstOrDefault() ?? OutreachCampaigns.GeneralId.ToString();

    public AddressPoint? NearestAddress(out NearestBox found)
    {
        int? box = NearestLetterbox(out found);
        return box is { } letterbox && Graph is { } graph && _state is not null ? EngineInputs.Address(graph, _state.CurrentRegionId, letterbox) : null;
    }

    public async Task<string?> NoJunkMailAsync()
    {
        if (_state is null || NearestAddress(out _) is not { } address)
            return null;
        string id = Guid.NewGuid().ToString();
        await outbox.EnqueueAsync(Service + "NoJunkMail", new NoJunkMail { Id = id, Address = address }, OutreachContractsModel.Instance);
        _state.Marked.Add(id);
        if (address.AddressKey != 0)
            _state.MarkedKeys[id] = address.AddressKey;
        if (_state.SentParts.Any(part => part.Holds(address.Street, (int)address.Side, address.Along)))
        {
            _state.TakenOff.Add(id);
            _state.NotDelivered++;
        }
        await SaveStateAsync();
        Changed?.Invoke();
        return id;
    }

    public async Task UndoNoJunkMailAsync(string id)
    {
        if (_state is null || !_state.Marked.Remove(id))
            return;
        _state.MarkedKeys.Remove(id);
        if (_state.TakenOff.Remove(id))
            _state.NotDelivered--;
        await outbox.EnqueueAsync(Service + "UndoNoJunkMail", new MarkRef { Id = id }, OutreachContractsModel.Instance);
        await SaveStateAsync();
        Changed?.Invoke();
    }

    public async Task SkipThisBitAsync()
    {
        if (_state is null || _legs.Count == 0 || _progress?.Now is not { } now)
            return;
        foreach (SavedSide side in now.Step.Sides)
        {
            _legs[0].Follower.Skip(side.ToStretch());
            _state.Skipped.Add(side);
        }
        _progress = Measure(_state);
        await SaveStateAsync();
        Changed?.Invoke();
    }

    public async Task PauseAsync(bool paused)
    {
        if (_state is null)
            return;
        _state.Paused = paused;
        if (paused)
        {
            await DrainAsync();
            await location.StopAsync();
        }
        else
            _state.Tracking = await location.StartAsync(Purpose) == LocationStart.Running;
        await SaveStateAsync();
        Changed?.Invoke();
    }

    public async Task FinishAsync()
    {
        if (_state is null)
            return;
        await DrainAsync();
        await location.StopAsync();
        _state.Finished = true;
        _state.EndedAt = time.GetUtcNow().UtcDateTime;
        await SaveStateAsync();
        Changed?.Invoke();
    }

    public async Task KeepWalkingAsync()
    {
        if (_state is null)
            return;
        _state.Finished = false;
        _state.EndedAt = null;
        _state.Paused = false;
        _state.Tracking = await location.StartAsync(Purpose) == LocationStart.Running;
        await SaveStateAsync();
        Changed?.Invoke();
    }

    public async Task SaveAsync(IReadOnlySet<int> kept)
    {
        if (_state is not { } state)
            return;
        await _working.WaitAsync();
        try
        {
            WalkProgress? progress = _progress ?? Measure(state);
            (List<(Leg, SideStretch)> extra, List<(Leg, SideStretch)> takenBack) = state.Freeform ? SeenChanges(kept) : StepChanges(progress, kept);
            await SendPieceAsync(state, ended: true, force: true, extra, takenBack);
            JustSaved = await RememberAsync(state, progress);
            await location.ClearAsync(state.FixLatest);
            _state = null;
            _legs.Clear();
            _progress = null;
            await preferences.SetAsync(StateKey, null);
        }
        finally
        {
            _working.Release();
        }
        Changed?.Invoke();
    }

    public async Task<IReadOnlyList<WalkHistoryEntry>> HistoryAsync()
    {
        string? json = await preferences.GetAsync(HistoryKey);
        return string.IsNullOrEmpty(json) ? [] : JsonSerializer.Deserialize(json, WalkJson.Default.ListWalkHistoryEntry) ?? [];
    }

    public int LetterboxesOf(IReadOnlySet<int> kept)
    {
        if (_state is not { } state)
            return 0;
        (List<(Leg, SideStretch)> extra, List<(Leg, SideStretch)> takenBack) = state.Freeform ? SeenChanges(kept) : StepChanges(_progress ?? Measure(state), kept);
        return Letterboxes(Tally(state, extra, takenBack).Parts, state);
    }

    public KeptRoute? Rest(IReadOnlySet<int> kept)
    {
        if (_state is not { Freeform: false } state || _legs.Count == 0)
            return null;
        WalkProgress? progress = _progress ?? Measure(state);
        (List<(Leg, SideStretch)> extra, List<(Leg, SideStretch)> takenBack) = StepChanges(progress, kept);
        List<SentPart> parts = Tally(state, extra, takenBack).Parts;
        Leg leg = _legs[0];
        OutreachMarks marks = Marks(state);
        List<RecordStretch> left = [];
        foreach (StepProgress step in (progress?.Steps ?? []).Where(step => step.Step.Delivers && !kept.Contains(step.Index)))
            foreach (SavedSide side in step.Step.Sides)
            {
                RecordStretch whole = StretchOf(leg, side.ToStretch());
                left.AddRange(Unsent(parts, whole)
                    .Select(gap => StretchOf(leg, side.ToStretch() with { From = gap.From / (double)OutreachRules.WholeStreet, To = gap.To / (double)OutreachRules.WholeStreet }, marks))
                    .Where(stretch => stretch.To > stretch.From));
            }
        int letterboxes = left.Sum(stretch => stretch.Letterboxes);
        if (letterboxes == 0)
            return null;
        RoutingPoint stop = progress?.You ?? (EngineInputs.SideStretch(leg.Graph, left[0]) is { } first ? leg.Graph.Projection.ToGeo(leg.Graph.PointAt(first.Street, first.From)) : new RoutingPoint(0, 0));
        DateTime now = time.GetUtcNow().UtcDateTime;
        return new KeptRoute
        {
            Id = Guid.NewGuid().ToString(),
            Name = state.RouteId.Length > 0 ? state.Name : StreetsOf(leg.Graph, left),
            Campaigns = [.. state.Campaigns],
            Mode = state.Mode,
            RegionId = leg.RegionId,
            Sides = [.. left.Select(stretch => new KeptSide { Street = stretch.Street, Side = (int)stretch.Side, From = stretch.From, To = stretch.To })],
            StopLat = stop.Lat,
            StopLon = stop.Lon,
            WalkedAt = state.StartedAt,
            Until = now + KeptRoutes.KeptFor,
            Letterboxes = letterboxes,
        };
    }

    private static string StreetsOf(StreetGraph graph, IEnumerable<RecordStretch> stretches)
    {
        List<string> names = [.. stretches.Select(stretch => EngineInputs.SideStretch(graph, stretch)).OfType<SideStretch>()
            .Select(side => graph.Street(side.Street).Name).Where(name => name.Length > 0 && name != WalkLeg.Unnamed).Distinct()];
        return names.Count switch
        {
            0 => "Your route",
            1 => names[0],
            2 => $"{names[0]} & {names[1]}",
            _ => $"{names[0]}, {names[1]} and more",
        };
    }

    public int Metres => Math.Max((int)Math.Round(WalkedMetres), _state?.SentMetres ?? 0);

    private static int Letterboxes(IEnumerable<SentPart> parts, WalkState state) => Math.Max(0, parts.Sum(part => part.Letterboxes) - state.NotDelivered);

    private sealed record WalkTally(List<RecordStretch> Covered, List<SentPart> Parts, List<RecordStretch> Uncovered, List<RecordStretch> Skipped);

    private WalkTally Tally(WalkState state, IReadOnlyList<(Leg Leg, SideStretch Side)>? extra, IReadOnlyList<(Leg Leg, SideStretch Side)>? takenBack)
    {
        List<RecordStretch> uncovered = [.. (takenBack ?? []).Select(taken => StretchOf(taken.Leg, taken.Side))];
        List<RecordStretch> skipped = _legs.Count == 0 ? [] : [.. state.Skipped.Select(side => StretchOf(_legs[0], side.ToStretch()))
            .Where(stretch => !state.Sent.Contains(SkippedPrefix + Key(state, stretch)))];
        List<SentPart> parts = [.. state.SentParts.Where(part => !uncovered.Any(part.Overlaps) && !skipped.Any(part.Overlaps))];
        List<RecordStretch> covered = [];
        OutreachMarks marks = Marks(state);
        foreach ((Leg leg, SideStretch side) in _legs.SelectMany(leg => leg.Follower.Covered.Select(side => (leg, side))).Concat(extra ?? []))
        {
            RecordStretch whole = StretchOf(leg, side);
            foreach ((int from, int to) in Unsent(parts, whole))
            {
                RecordStretch part = StretchOf(leg, side with { From = from / (double)OutreachRules.WholeStreet, To = to / (double)OutreachRules.WholeStreet }, marks);
                if (part.To <= part.From || uncovered.Any(taken => taken.Street == part.Street && taken.Side == part.Side && taken.From < part.To && taken.To > part.From))
                    continue;
                covered.Add(part);
                parts.Add(new SentPart { Street = part.Street, Side = (int)part.Side, From = part.From, To = part.To, Letterboxes = part.Letterboxes });
            }
        }
        return new WalkTally(covered, parts, uncovered, skipped);
    }

    private static IEnumerable<(int From, int To)> Unsent(List<SentPart> parts, RecordStretch stretch)
    {
        int at = stretch.From;
        foreach (SentPart sent in parts.Where(part => part.Street == stretch.Street && part.Side == (int)stretch.Side && part.To > stretch.From && part.From < stretch.To)
                     .OrderBy(part => part.From))
        {
            if (sent.From > at)
                yield return (at, sent.From);
            at = Math.Max(at, sent.To);
        }
        if (at < stretch.To)
            yield return (at, stretch.To);
    }

    private OutreachMarks Marks(WalkState state) => state.MarkedKeys.Count == 0
        ? _known
        : _known with { NoJunkMail = _known.NoJunkMail.Concat(state.MarkedKeys.Values).ToHashSet() };

    private (List<(Leg, SideStretch)> Extra, List<(Leg, SideStretch)> TakenBack) StepChanges(WalkProgress? progress, IReadOnlySet<int> kept)
    {
        List<(Leg, SideStretch)> extra = [];
        List<(Leg, SideStretch)> takenBack = [];
        if (_legs.Count == 0)
            return (extra, takenBack);
        Leg leg = _legs[0];
        foreach (StepProgress step in progress?.Steps ?? [])
        {
            bool walked = step.Share >= StepDoneShare;
            bool keep = kept.Contains(step.Index);
            if (keep && !walked)
                extra.AddRange(step.Step.Sides.Select(side => (leg, side.ToStretch())));
            else if (!keep && walked)
                takenBack.AddRange(step.Step.Sides.Select(side => (leg, side.ToStretch())));
        }
        return (extra, takenBack);
    }

    private (List<(Leg, SideStretch)> Extra, List<(Leg, SideStretch)> TakenBack) SeenChanges(IReadOnlySet<int> kept)
    {
        List<(Leg, SideStretch)> takenBack = [];
        int index = 0;
        foreach (Leg leg in _legs)
            foreach (SeenStreet street in leg.Follower.Seen())
            {
                if (!kept.Contains(index++))
                    takenBack.AddRange(street.Sides.Select(side => (leg, side)));
            }
        return ([], takenBack);
    }

    private async Task HandOverIfLeftAsync(WalkState state, LocationFix fix, HashSet<string> notReady)
    {
        List<StreetRegion> known = [.. _regions.Select(StreetRegionOf)];
        if (known.FirstOrDefault(candidate => candidate.Id == _legs[^1].RegionId) is not { } here
            || RegionHandOver.Next(here, known, new RoutingPoint(fix.Lat, fix.Lon)) is not { } next || notReady.Contains(next.Id)
            || _regions.FirstOrDefault(candidate => candidate.Id == next.Id) is not { } region)
            return;
        if (await regions.GraphAsync(region) is not { } graph)
        {
            notReady.Add(next.Id);
            return;
        }
        state.FixLatest = fix.Seq;
        await SendPieceAsync(state, ended: false, force: true);
        _legs.Add(new Leg(region.Id, region.Version, graph, Follower!.HandOver(graph, fix.At)));
        state.HandOvers.Add(new SavedHandOver { RegionId = region.Id, RegionVersion = region.Version, At = fix.At.UtcDateTime });
    }

    private static StreetRegion StreetRegionOf(OutreachRegion region)
    {
        GeoBounds core = RegionMaps.Bounds(region.Core);
        return new StreetRegion(region.Id, region.Name, region.Version, region.BuiltAt, RegionMaps.Bounds(region.Bounds), core, core.Centre, region.Attribution);
    }

    private async Task<DateTimeOffset> LastActiveAsync(WalkState state)
    {
        long latest = (await location.FixesAsync(long.MaxValue)).Latest;
        LocationFix? last = latest > 0 ? (await location.FixesAsync(latest - 1)).Fixes.LastOrDefault() : null;
        DateTimeOffset started = At(state.StartedAt);
        DateTimeOffset sent = At(state.LastSentAt);
        return new[] { started, sent, last?.At ?? started }.Max();
    }

    private async Task<long> RecentFixAsync(long latest)
    {
        if (latest <= 0)
            return latest;
        LocationFix? last = (await location.FixesAsync(latest - 1)).Fixes.LastOrDefault();
        return last is not null && time.GetUtcNow() - last.At <= RecentFix ? latest - 1 : latest;
    }

    private async Task PrepareAsync(WalkState state)
    {
        _legs.Clear();
        _progress = null;
        OutreachNow now = await store.LoadAsync();
        _regions = now.Regions;
        _known = EngineInputs.Marks(now.Skips, now.Exclusions);
        OutreachRegion? first = now.Regions.FirstOrDefault(region => region.Id == state.RegionId);
        StreetGraph? graph = first is null ? null : await regions.GraphAsync(first);
        if (graph is null || graph.Region.Version != state.RegionVersion && first?.Version != state.RegionVersion)
            return;
        WalkFollower follower = new(graph);
        foreach (SavedSwitch change in state.Switches)
            follower.SetLetterboxing(change.On, At(change.At));
        foreach (SavedSide skipped in state.Skipped)
            follower.Skip(skipped.ToStretch());
        _legs.Add(new Leg(state.RegionId, state.RegionVersion, graph, follower));
        LocationFixes fixes = await location.FixesAsync(state.FixFrom);
        int handedOver = 0;
        foreach (LocationFix fix in fixes.Fixes.Where(fix => fix.Seq > state.FixFrom))
        {
            while (handedOver < state.HandOvers.Count && fix.At > At(state.HandOvers[handedOver].At))
                await ReplayHandOverAsync(state.HandOvers[handedOver++]);
            Follower!.Add(Gps(fix));
        }
        while (handedOver < state.HandOvers.Count)
            await ReplayHandOverAsync(state.HandOvers[handedOver++]);
        state.FixLatest = Math.Max(state.FixLatest, fixes.Latest);
        _progress = Measure(state);
    }

    private async Task ReplayHandOverAsync(SavedHandOver handOver)
    {
        if (_regions.FirstOrDefault(candidate => candidate.Id == handOver.RegionId) is { } region && await regions.GraphAsync(region) is { } graph)
            _legs.Add(new Leg(handOver.RegionId, handOver.RegionVersion, graph, Follower!.HandOver(graph, At(handOver.At))));
    }

    private WalkProgress? Measure(WalkState state)
    {
        if (_legs.Count == 0 || Follower is not { } follower)
            return null;
        StreetGraph graph = _legs[0].Graph;
        IReadOnlyList<SideStretch> covered = _legs[0].Follower.Covered;
        Dictionary<(int, Side), List<SideStretch>> byStreet = covered.GroupBy(c => (c.Street, c.Side)).ToDictionary(g => g.Key, g => g.ToList());
        List<StepProgress> steps = [];
        for (int i = 0; i < state.Steps.Count; i++)
        {
            SavedStep step = state.Steps[i];
            int total = 0, done = 0;
            foreach (SavedSide side in step.Sides)
            {
                LetterboxRange boxes = graph.Between(side.Street, (Side)side.Side, side.From, side.To);
                byStreet.TryGetValue((side.Street, (Side)side.Side), out List<SideStretch>? walked);
                for (int box = boxes.Start; box < boxes.End; box++)
                {
                    if (!graph.LetterboxKindOf(box).IsHome())
                        continue;
                    total++;
                    double along = graph.LetterboxAlong(box);
                    if (walked?.Any(c => along >= c.From - 0.0005 && along <= c.To + 0.0005) == true)
                        done++;
                }
            }
            double share = step.Delivers ? total == 0 ? 1 : done / (double)total : 0;
            steps.Add(new StepProgress(i, step, done, share));
        }
        IReadOnlyList<GpsFix> fixes = follower.Fixes;
        GpsFix? last = fixes.Count > 0 ? fixes[^1] : null;
        int current = CurrentStep(steps);
        int letterboxes = state.Freeform ? Seen().Sum(seen => seen.Street.Letterboxes) : steps.Sum(step => step.Done);
        StreetPosition? where = follower.Where();
        return new WalkProgress(
            steps,
            current,
            letterboxes,
            (int)Math.Round(WalkedMetres),
            (state.EndedAt ?? time.GetUtcNow().UtcDateTime) - state.StartedAt,
            last?.Point,
            last?.Accuracy ?? 0,
            _legs.Any(leg => leg.Follower.Fixes.Count > 0),
            where is { } position ? Graph!.Street(position.Street).Name : "",
            (int)Math.Round(DrivenMetres));
    }

    private double WalkedMetres => _legs.Sum(leg => leg.Follower.WalkedMetres);

    private double DrivenMetres => _legs.Sum(leg => leg.Follower.DrivenMetres);

    private int CurrentStep(IReadOnlyList<StepProgress> steps)
    {
        StreetPosition? where = _legs.Count == 1 ? Follower?.Where() : null;
        int lastDone = -1;
        for (int i = 0; i < steps.Count; i++)
            if (steps[i].Step.Delivers && steps[i].Share >= StepDoneShare)
                lastDone = i;
        if (where is { } position)
        {
            int onStreet = Enumerable.Range(Math.Max(0, lastDone), steps.Count - Math.Max(0, lastDone))
                .FirstOrDefault(i => steps[i].Step.Delivers && steps[i].Share < StepDoneShare
                                     && steps[i].Step.Sides.Any(side => side.Street == position.Street && side.Side == (int)position.Side), -1);
            if (onStreet >= 0)
                return onStreet;
        }
        for (int i = lastDone + 1; i < steps.Count; i++)
            if (steps[i].Step.Delivers && steps[i].Share < StepDoneShare)
                return i;
        return steps.Count;
    }

    private int? NearestLetterbox(out NearestBox found)
    {
        found = NearestBox.NoFix;
        if (Graph is not { } graph || Follower is not { } follower || follower.Fixes.Count == 0)
            return null;
        Flat flat = graph.Projection.ToFlat(follower.Fixes[^1].Point);
        if (graph.Index.Nearest(flat, NearestBoxMetres, street => graph.Street(street).CanDeliver) is not { } position || Closest(graph, position) is not { } box)
        {
            found = NearestBox.TooFar;
            return null;
        }
        found = NearestBox.Found;
        return box;
    }

    private static int? Closest(StreetGraph graph, StreetPosition position)
    {
        LetterboxRange boxes = graph.Letterboxes(position.Street, position.Side);
        int? best = null;
        double nearest = double.MaxValue;
        for (int box = boxes.Start; box < boxes.End; box++)
        {
            if (!graph.LetterboxKindOf(box).IsHome())
                continue;
            double gap = Math.Abs(graph.LetterboxAlong(box) - position.Along);
            if (gap < nearest)
            {
                nearest = gap;
                best = box;
            }
        }
        return best;
    }

    private async Task<bool> SendPieceAsync(WalkState state, bool ended, bool force,
        IReadOnlyList<(Leg Leg, SideStretch Side)>? extra = null, IReadOnlyList<(Leg Leg, SideStretch Side)>? takenBack = null)
    {
        WalkTally tally = Tally(state, extra, takenBack);
        List<RecordStretch> covered = tally.Covered;
        List<RecordStretch> skipped = [.. tally.Skipped.DistinctBy(stretch => Key(state, stretch))];
        List<RecordStretch> uncovered = tally.Uncovered;
        int metres = (int)Math.Round(WalkedMetres);
        int driven = (int)Math.Round(DrivenMetres);
        bool news = covered.Count > 0 || skipped.Count > 0 || uncovered.Count > 0 || metres - state.SentMetres >= 50
                    || state.Conversations != state.SentConversations || state.Doors != state.SentDoors || state.Tracts != state.SentTracts
                    || driven != state.SentDriven || state.NotDelivered != state.SentNotDelivered;
        if (!force && !ended && !news)
            return false;
        DateTime at = time.GetUtcNow().UtcDateTime;
        if (!state.Letterboxing && covered.Count > 0)
        {
            await EnqueueAsync(Piece(state, at, ended: false, letterboxing: true) with { Covered = covered });
            covered = [];
        }
        await EnqueueAsync(Piece(state, at, ended, state.Letterboxing) with
        {
            Metres = Math.Max(0, metres - state.SentMetres),
            Covered = covered,
            Skipped = skipped,
            Uncovered = uncovered,
            Doors = state.Doors - state.SentDoors,
            Conversations = state.Conversations - state.SentConversations,
            Tracts = state.Tracts - state.SentTracts,
            Driven = Math.Max(0, driven - state.SentDriven),
            NotDelivered = state.NotDelivered - state.SentNotDelivered,
        });
        state.SentParts = tally.Parts;
        foreach (RecordStretch stretch in skipped)
            state.Sent.Add(SkippedPrefix + Key(state, stretch));
        state.SentNotDelivered = state.NotDelivered;
        state.SentMetres = Math.Max(state.SentMetres, metres);
        state.SentConversations = state.Conversations;
        state.SentDoors = state.Doors;
        state.SentTracts = state.Tracts;
        state.SentDriven = Math.Max(state.SentDriven, driven);
        state.LastSentAt = at;
        return true;
    }

    private sealed record PieceDraft(
        WalkState State, DateTime SentAt, bool Ended, bool Letterboxing, int Metres = 0, List<RecordStretch>? Covered = null, List<RecordStretch>? Skipped = null,
        List<RecordStretch>? Uncovered = null, int Doors = 0, int Conversations = 0, int Tracts = 0, int Driven = 0, int NotDelivered = 0);

    private static PieceDraft Piece(WalkState state, DateTime at, bool ended, bool letterboxing) => new(state, at, ended, letterboxing);

    private async Task EnqueueAsync(PieceDraft draft)
    {
        WalkState state = draft.State;
        await outbox.EnqueueAsync(Service + "RecordWalk", new WalkPiece
        {
            WalkId = state.WalkId,
            Seq = ++state.Seq,
            Campaigns = [.. state.Campaigns],
            Mode = state.Mode,
            DayId = state.DayId,
            RouteId = state.RouteId,
            StartedAt = state.StartedAt,
            At = draft.SentAt,
            Metres = draft.Metres,
            Covered = draft.Covered ?? [],
            Skipped = draft.Skipped ?? [],
            Uncovered = draft.Uncovered ?? [],
            Doors = draft.Doors,
            Conversations = draft.Conversations,
            Ended = draft.Ended,
            WithPartner = state.WithPartner,
            Letterboxing = draft.Letterboxing,
            Tracts = draft.Tracts,
            Region = state.CurrentRegionId,
            Freeform = state.Freeform,
            Driven = draft.Driven,
            NotDelivered = draft.NotDelivered,
        }, OutreachContractsModel.Instance);
    }

    public void ForgetJustSaved() => JustSaved = null;

    private async Task<WalkHistoryEntry> RememberAsync(WalkState state, WalkProgress? progress)
    {
        List<WalkHistoryEntry> history = [.. await HistoryAsync()];
        WalkHistoryEntry saved = new()
        {
            WalkId = state.WalkId,
            StartedAt = state.StartedAt,
            EndedAt = state.EndedAt ?? time.GetUtcNow().UtcDateTime,
            Metres = Math.Max(progress?.Metres ?? 0, state.SentMetres),
            Letterboxes = Letterboxes(state.SentParts, state),
            Conversations = state.Conversations,
            Doors = state.Doors,
            Mode = state.Mode,
            Campaigns = [.. state.Campaigns],
            Name = state.Name,
            Tracts = state.Tracts,
            Freeform = state.Freeform,
        };
        history.Insert(0, saved);
        await preferences.SetAsync(HistoryKey, JsonSerializer.Serialize(history.Take(HistoryKept).ToList(), WalkJson.Default.ListWalkHistoryEntry));
        return saved;
    }

    private async Task<WalkState?> ReadStateAsync()
    {
        string? json = await preferences.GetAsync(StateKey);
        if (string.IsNullOrEmpty(json))
            return null;
        try
        {
            return JsonSerializer.Deserialize(json, WalkJson.Default.WalkState);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private async Task SaveStateAsync()
    {
        if (_state is not null)
            await preferences.SetAsync(StateKey, JsonSerializer.Serialize(_state, WalkJson.Default.WalkState));
    }

    private static RecordStretch StretchOf(Leg leg, SideStretch side, OutreachMarks? marks = null) => EngineInputs.Stretch(leg.Graph, leg.RegionId, leg.RegionVersion, side, marks);

    private static GpsFix Gps(LocationFix fix) => new(fix.At, new RoutingPoint(fix.Lat, fix.Lon), fix.Accuracy);

    private static DateTimeOffset At(DateTime utc) => new(DateTime.SpecifyKind(utc, DateTimeKind.Utc));

    private static string Key(WalkState state, RecordStretch stretch)
    {
        string key = $"{stretch.Street}|{(int)stretch.Side}|{stretch.From}|{stretch.To}";
        return stretch.Region == state.RegionId ? key : $"{stretch.Region}|{key}";
    }
}

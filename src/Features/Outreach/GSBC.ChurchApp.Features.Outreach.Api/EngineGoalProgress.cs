using GSBC.ChurchApp.Features.Outreach.Api.Data;
using GSBC.ChurchApp.Features.Outreach.Contracts;
using GSBC.ChurchApp.Features.Outreach.Maps.Contracts;
using GSBC.ChurchApp.Features.Outreach.Routing;
using GSBC.ChurchApp.Platform.Common;
using Microsoft.EntityFrameworkCore;
using CoveredStretch = GSBC.ChurchApp.Features.Outreach.Routing.CoveredStretch;
using RoutingPoint = GSBC.ChurchApp.Features.Outreach.Routing.GeoPoint;

namespace GSBC.ChurchApp.Features.Outreach.Api;

internal sealed class EngineGoalProgress(OutreachDbContext db, IRegionSquares regions, TimeProvider time) : IGoalProgress
{
    private readonly Dictionary<string, StreetGraph?> _graphs = [];
    private OutreachMarks? _marks;

    public async Task<AreaDone?> AreaAsync(GoalRecord goal, DateTime since, CancellationToken cancellationToken)
    {
        List<RoutingPoint> area = [.. goal.AreaLats.Zip(goal.AreaLngs, (lat, lng) => new RoutingPoint(lat, lng))];
        OutreachMarks marks = _marks ??= await MarksAsync(cancellationToken);
        GoalProgress total = default;
        bool any = false;
        foreach (string region in goal.Regions)
        {
            if (await GraphAsync(region, cancellationToken) is not { } graph)
                continue;
            any = true;
            Guid? campaign = goal.CampaignId;
            List<CoverageRecord> rows = await db.Coverage.AsNoTracking()
                .Where(coverage => coverage.Region == region && coverage.ExpiredAt == null && coverage.At >= since && (campaign == null || coverage.CampaignId == campaign))
                .ToListAsync(cancellationToken);
            total += GoalProgress.Of(graph, area, goal.StartsOn, rows.Select(row => Covered(graph, row)).OfType<CoveredStretch>(), marks);
        }
        return any ? new AreaDone(total.Letterboxes, total.Done) : null;
    }

    private static CoveredStretch? Covered(StreetGraph graph, CoverageRecord row) =>
        StreetKey.TryParse(row.Street, out StreetKey key) && graph.StreetOf(key) is { } street && row.From < row.To
            ? new CoveredStretch(
                new SideStretch(street, row.Side == StreetSide.Right ? Side.Right : Side.Left, row.From / (double)OutreachRules.WholeStreet, row.To / (double)OutreachRules.WholeStreet),
                ChurchTime.DayOf(row.At))
            : null;

    private async Task<StreetGraph?> GraphAsync(string region, CancellationToken cancellationToken)
    {
        if (!_graphs.TryGetValue(region, out StreetGraph? graph))
            _graphs[region] = graph = await regions.StreetsAsync(region, cancellationToken) is { } bytes ? StreetGraphFile.Read(bytes) : null;
        return graph;
    }

    private async Task<OutreachMarks> MarksAsync(CancellationToken cancellationToken)
    {
        DateTime now = time.GetUtcNow().UtcDateTime;
        List<SkipRecord> skips = await db.Skips.AsNoTracking().Where(skip => skip.AddressKey != 0 && (skip.Until == null || skip.Until > now)).ToListAsync(cancellationToken);
        List<ExclusionAddressRecord> addresses = await db.ExclusionAddresses.AsNoTracking().Where(address => address.AddressKey != 0).ToListAsync(cancellationToken);
        List<ExclusionZoneRecord> zones = await db.ExclusionZones.AsNoTracking().ToListAsync(cancellationToken);
        return new OutreachMarks
        {
            NoJunkMail = skips.Where(skip => skip.Kind == SkipKind.NoJunkMail).Select(skip => skip.AddressKey).ToHashSet(),
            Hostile = skips.Where(skip => skip.Kind == SkipKind.Hostile).Select(skip => skip.AddressKey).ToHashSet(),
            Excluded = addresses.Select(address => address.AddressKey).ToHashSet(),
            ExcludedZones = [.. zones.Where(zone => zone.AreaLats.Count >= 3)
                .Select(zone => (IReadOnlyList<RoutingPoint>)zone.AreaLats.Zip(zone.AreaLngs, (lat, lng) => new RoutingPoint(lat, lng)).ToList())],
        };
    }
}

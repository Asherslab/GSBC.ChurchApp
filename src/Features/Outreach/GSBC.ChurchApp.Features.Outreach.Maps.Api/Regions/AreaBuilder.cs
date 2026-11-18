using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using GSBC.ChurchApp.Features.Outreach.Maps.Api.Addresses;
using GSBC.ChurchApp.Features.Outreach.Maps.Api.Data;
using GSBC.ChurchApp.Features.Outreach.Maps.Api.Geo;
using GSBC.ChurchApp.Features.Outreach.Maps.Api.LandUse;
using GSBC.ChurchApp.Features.Outreach.Maps.Api.Sources;
using GSBC.ChurchApp.Features.Outreach.Maps.Api.Streets;
using GSBC.ChurchApp.Features.Outreach.Maps.Api.Tiles;
using GSBC.ChurchApp.Features.Outreach.Maps.Contracts;
using GSBC.ChurchApp.Features.Outreach.Routing;
using GSBC.ChurchApp.Platform.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace GSBC.ChurchApp.Features.Outreach.Maps.Api.Regions;

internal sealed class AreaBuilder(OutreachMapsDbContext db, IMapSources sources, AddressIndex addressIndex, IBlobStore blobs, TimeProvider time, IOptions<MapSourcesOptions> options)
{
    private const double StreetMarginMetres = 500;
    private const int FetchSteps = 4;
    private const string MapContentType = "application/vnd.pmtiles";
    private const string MapExtension = "pmtiles";
    private static readonly string StreetsExtension = StreetGraphFile.Extension.TrimStart('.');

    private DateTime Now => time.GetUtcNow().UtcDateTime;

    public async Task BuildAsync(MapAreaRecord area, CancellationToken cancellationToken)
    {
        Stopwatch elapsed = Stopwatch.StartNew();
        MapGrid grid = RegionGrid.GridOf(area);
        List<MapSquareRecord> pending = await Mine(area).Where(square => square.Pending)
            .OrderBy(square => square.Row).ThenBy(square => square.Column).ToListAsync(cancellationToken);
        List<List<MapSquareRecord>> groups = MapCells.Groups(pending, square => new CellRef { Row = square.Row, Column = square.Column });
        (area.StepsDone, area.Steps) = (0, groups.Count * FetchSteps + pending.Count);
        foreach (List<MapSquareRecord> group in groups)
            await BuildCellsAsync(area, grid, group, elapsed, cancellationToken);

        bool more = await Mine(area).AnyAsync(square => square.Pending, cancellationToken);
        area.State = more ? MapAreaStates.Waiting : MapAreaStates.Built;
        area.Stage = null;
        (area.StepsDone, area.Steps) = (0, 0);
        area.Problem = null;
        if (!more)
            area.BuiltAt = Now;
        db.FeedChanges.Add(RegionFeed.BuildChanged(area.Id, Now));
        await db.SaveChangesAsync(cancellationToken);
    }

    private IQueryable<MapSquareRecord> Mine(MapAreaRecord area) =>
        db.Squares.Where(square => db.Cells.Any(cell => cell.AreaId == area.Id && cell.On && cell.SquareId == square.Id));

    private async Task BuildCellsAsync(MapAreaRecord area, MapGrid grid, List<MapSquareRecord> queued, Stopwatch elapsed, CancellationToken cancellationToken)
    {
        HashSet<string> stillOn = await OnAsync([.. queued.Select(square => square.Id)], cancellationToken);
        List<MapSquareRecord> pending = [.. queued.Where(square => stillOn.Contains(square.Id))];
        area.Steps -= queued.Count - pending.Count + (pending.Count == 0 ? FetchSteps : 0);
        if (pending.Count == 0)
            return;
        Dictionary<string, MapSquareRecord> records = pending.ToDictionary(square => square.Id);
        List<RegionCell> cells = pending.Select(square => RegionGrid.CellOf(area.GridId, grid, square.Row, square.Column)).ToList();
        GeoBounds reach = RegionGrid.Union(cells.Select(cell => cell.Bounds));

        HashSet<string> building = records.Keys.ToHashSet();
        AreaStreets streets = await PlaceLetterboxesAsync(area, cells, building, reach, cancellationToken);
        IRangeReader tiles = await sources.TilesAsync(cancellationToken);

        HashSet<string> taken = (await db.Regions.Where(region => !building.Contains(region.Id))
            .Select(region => region.Name).ToListAsync(cancellationToken)).ToHashSet();
        List<(RegionCell Cell, string Name)> kept = Named(cells.Where(cell => streets.HomesIn(cell.Core) > 0).Select(cell => (cell, streets.NameFor(cell.Core))).ToList(), area.Name, taken);
        area.Steps -= cells.Count - kept.Count;
        for (int i = 0; i < kept.Count; i++)
        {
            MapSquareRecord record = records[kept[i].Cell.Id];
            if (!await IsOnAsync(record.Id, cancellationToken))
            {
                area.Steps--;
                continue;
            }
            await StageAsync(area, $"Building {kept[i].Name} ({i + 1}\u00a0of\u00a0{kept.Count})", cancellationToken);
            await PublishAsync(area, kept[i].Cell, kept[i].Name, record, streets, tiles, cancellationToken);
        }
        HashSet<string> withHomes = kept.Select(pair => pair.Cell.Id).ToHashSet();
        await using (await RegionFilesLock.TakeAsync(db, cancellationToken))
        {
            HashSet<string> on = await OnAsync(building, cancellationToken);
            List<MapSquareRecord> empty = pending.Where(cell => !withHomes.Contains(cell.Id) && on.Contains(cell.Id)).ToList();
            foreach (MapSquareRecord cell in empty)
                (cell.Pending, cell.Empty) = (false, true);
            await RemoveAsync(empty.Select(cell => cell.Id).ToHashSet(), cancellationToken);
            await ForgetOldFilesAsync(cancellationToken);
        }

        List<string> mine = await Mine(area).Select(square => square.Id).ToListAsync(cancellationToken);
        List<RegionRecord> regions = await db.Regions.AsNoTracking().Where(region => mine.Contains(region.Id)).ToListAsync(cancellationToken);
        PlacementCounts counts = streets.Counts;
        area.Report = JsonSerializer.Serialize(new MapAreaReport
        {
            Streets = streets.Network.Segments.Count,
            Addresses = counts.Addresses,
            Placed = counts.Placed,
            Homes = counts.Homes,
            Checks = counts.Checks,
            Skipped = counts.Skipped,
            FootpathsBesideRoads = streets.Network.PathsBesideRoads,
            StreetsBytes = regions.Sum(region => region.StreetsBytes),
            MapBytes = regions.Sum(region => region.MapBytes),
            Seconds = (int)elapsed.Elapsed.TotalSeconds,
        });
    }

    private async Task<AreaStreets> PlaceLetterboxesAsync(MapAreaRecord area, List<RegionCell> cells, IReadOnlyCollection<string> building, GeoBounds reach, CancellationToken cancellationToken)
    {
        await StageAsync(area, "Fetching streets from OpenStreetMap", cancellationToken);
        OsmData osm = await sources.StreetsAsync(reach.Grown(StreetMarginMetres), cancellationToken);
        await StageAsync(area, "Fetching addresses", cancellationToken);
        IReadOnlyList<AddressPoint> addresses = await sources.AddressesAsync(reach, cancellationToken);
        await StageAsync(area, "Fetching land use and zoning", cancellationToken);
        LandUseMap landUse = await sources.LandUseAsync(reach, cancellationToken);
        await StageAsync(area, "Placing letterboxes on streets", cancellationToken);
        AreaStreets streets = AreaStreets.Build(osm, addresses, landUse, reach.Centre);
        await using (await RegionFilesLock.TakeAsync(db, cancellationToken))
        {
            HashSet<string> on = await OnAsync(building, cancellationToken);
            List<(string RegionId, GeoBounds Core)> withHomes = [.. cells.Where(cell => on.Contains(cell.Id) && streets.HomesIn(cell.Core) > 0).Select(cell => (cell.Id, cell.Core))];
            await addressIndex.ReplaceAsync(on, AddressIndex.Rows(addresses, withHomes), cancellationToken);
        }
        return streets;
    }

    private static List<(RegionCell Cell, string Name)> Named(List<(RegionCell Cell, string Name)> cells, string areaName, IReadOnlySet<string> taken)
    {
        Dictionary<string, int> uses = cells.GroupBy(cell => cell.Name).ToDictionary(group => group.Key, group => group.Count());
        HashSet<string> given = [.. taken];
        return cells.Select(cell =>
        {
            string name = cell.Name.Length == 0 ? areaName : cell.Name;
            if (uses.GetValueOrDefault(cell.Name) < 2 && cell.Name.Length > 0 && given.Add(name))
                return (cell.Cell, name);
            int number = 1;
            while (!given.Add($"{name} {number}"))
                number++;
            return (cell.Cell, $"{name} {number}");
        }).ToList();
    }

    private async Task PublishAsync(MapAreaRecord area, RegionCell cell, string name, MapSquareRecord square, AreaStreets streets, IRangeReader tiles, CancellationToken cancellationToken)
    {
        DateTime now = Now;
        string fingerprint = Sha256(StreetGraphFile.ToBytes(streets.GraphFor(cell, RegionOf(cell, name, 0, DateTimeOffset.UnixEpoch))));
        string mapFile = Path.Combine(Path.GetTempPath(), $"gsbc-outreach-{Guid.NewGuid():N}.pmtiles");
        try
        {
            ExtractedTiles extracted;
            await using (FileStream output = File.Create(mapFile))
                extracted = await PmtilesExtract.ExtractAsync(tiles, cell.Bounds, options.Value.MaxZoom, output, cancellationToken);
            string mapKey = ContentAddress.KeyFor(await Sha256Async(mapFile, cancellationToken), MapExtension);

            await using RegionFilesLock held = await RegionFilesLock.TakeAsync(db, cancellationToken);
            if (!await IsOnAsync(cell.Id, cancellationToken))
                return;
            RegionRecord? region = await db.Regions.FindAsync([cell.Id], cancellationToken);
            long version = RegionVersions.Next(region, fingerprint, mapKey, square.Version);
            if (region is not null && version == region.Version)
            {
                if (region.Name != name)
                {
                    region.Name = name;
                    db.FeedChanges.Add(RegionFeed.Changed(region, blobs, now));
                }
                Published(square, region);
                await db.SaveChangesAsync(cancellationToken);
                return;
            }

            StreetGraph graph = streets.GraphFor(cell, RegionOf(cell, name, version, new DateTimeOffset(now)));
            byte[] streetBytes = StreetGraphFile.ToBytes(graph);
            string streetsKey = ContentAddress.KeyFor(Sha256(streetBytes), StreetsExtension);
            await PutAsync(streetsKey, () => new MemoryStream(streetBytes), StreetGraphFile.ContentType, cancellationToken);
            await PutAsync(mapKey, () => File.OpenRead(mapFile), MapContentType, cancellationToken);

            if (region is null)
            {
                region = new RegionRecord { Id = cell.Id, GridId = area.GridId, Name = name, StreetsKey = streetsKey, StreetsFingerprint = fingerprint, MapKey = mapKey };
                db.Regions.Add(region);
            }
            region.Name = name;
            (region.CoreSouth, region.CoreWest, region.CoreNorth, region.CoreEast) = (cell.Core.South, cell.Core.West, cell.Core.North, cell.Core.East);
            (region.South, region.West, region.North, region.East) = (cell.Bounds.South, cell.Bounds.West, cell.Bounds.North, cell.Bounds.East);
            region.Version = version;
            region.BuiltAt = now;
            region.StreetsKey = streetsKey;
            region.StreetsFingerprint = fingerprint;
            region.StreetsBytes = streetBytes.Length;
            region.MapKey = mapKey;
            region.MapBytes = extracted.Bytes;
            region.MapMaxZoom = extracted.MaxZoom;
            region.Letterboxes = Enumerable.Range(0, graph.StreetCount).Sum(graph.Homes);
            db.Files.Add(new RegionFileRecord { Key = streetsKey, RegionId = region.Id, Version = version });
            if (mapKey != streetsKey)
                db.Files.Add(new RegionFileRecord { Key = mapKey, RegionId = region.Id, Version = version });
            db.FeedChanges.Add(RegionFeed.Changed(region, blobs, now));
            Published(square, region);
            await db.SaveChangesAsync(cancellationToken);
        }
        finally
        {
            File.Delete(mapFile);
        }
    }

    private static void Published(MapSquareRecord square, RegionRecord region) =>
        (square.Pending, square.Empty, square.Version, square.Name) = (false, false, region.Version, region.Name);

    private Task<bool> IsOnAsync(string squareId, CancellationToken cancellationToken) =>
        db.Cells.AnyAsync(cell => cell.On && cell.SquareId == squareId, cancellationToken);

    private async Task<HashSet<string>> OnAsync(IReadOnlyCollection<string> squareIds, CancellationToken cancellationToken) =>
        [.. await db.Cells.Where(cell => cell.On && squareIds.Contains(cell.SquareId)).Select(cell => cell.SquareId).Distinct().ToListAsync(cancellationToken)];

    private static StreetRegion RegionOf(RegionCell cell, string name, long version, DateTimeOffset built) =>
        new(cell.Id, name, version, built, cell.Bounds, cell.Core, cell.Core.Centre, RegionFeed.Attribution);

    public async Task RemoveAsync(IReadOnlySet<string> regionIds, CancellationToken cancellationToken)
    {
        await addressIndex.RemoveAsync(regionIds, cancellationToken);
        List<RegionRecord> gone = await db.Regions.Where(region => regionIds.Contains(region.Id)).ToListAsync(cancellationToken);
        foreach (RegionRecord region in gone)
        {
            db.Regions.Remove(region);
            db.FeedChanges.Add(RegionFeed.Removed(region.Id, Now));
        }
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task ForgetOldFilesAsync(CancellationToken cancellationToken)
    {
        Dictionary<string, RegionRecord> regions = await db.Regions.AsNoTracking().ToDictionaryAsync(region => region.Id, cancellationToken);
        List<RegionFileRecord> files = await db.Files.ToListAsync(cancellationToken);
        List<RegionFileRecord> old = files.Where(file => !RegionVersions.Kept(file, regions.GetValueOrDefault(file.RegionId))).ToList();
        if (old.Count == 0)
            return;
        db.Files.RemoveRange(old);
        await db.SaveChangesAsync(cancellationToken);
        HashSet<string> stillUsed = files.Except(old).Select(file => file.Key).ToHashSet();
        foreach (string key in old.Select(file => file.Key).Distinct().Where(key => !stillUsed.Contains(key)))
            await blobs.DeleteAsync(BlobBucket.Public, key, cancellationToken);
    }

    private async Task PutAsync(string key, Func<Stream> open, string contentType, CancellationToken cancellationToken)
    {
        if (await blobs.FindAsync(BlobBucket.Public, key, cancellationToken) is not null)
            return;
        await using Stream content = open();
        await blobs.PutAsync(BlobBucket.Public, key, content, new BlobHeaders(contentType, ContentAddress.ImmutableCacheControl), cancellationToken);
    }

    private async Task StageAsync(MapAreaRecord area, string stage, CancellationToken cancellationToken)
    {
        area.Stage = stage;
        area.StepsDone++;
        db.FeedChanges.Add(RegionFeed.BuildChanged(area.Id, Now));
        await db.SaveChangesAsync(cancellationToken);
    }

    private static string Sha256(byte[] bytes) => ContentAddress.Sha256Of(bytes);

    private static async Task<string> Sha256Async(string path, CancellationToken cancellationToken)
    {
        await using FileStream stream = File.OpenRead(path);
        return Convert.ToHexStringLower(await SHA256.HashDataAsync(stream, cancellationToken));
    }
}

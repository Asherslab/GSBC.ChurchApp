using GSBC.ChurchApp.Features.Outreach.Maps.Api.Data;
using GSBC.ChurchApp.Features.Outreach.Maps.Contracts;
using GSBC.ChurchApp.Platform.Storage;
using Microsoft.EntityFrameworkCore;

namespace GSBC.ChurchApp.Features.Outreach.Maps.Api.Regions;

internal sealed class RegionSquares(OutreachMapsDbContext db, IBlobStore blobs) : IRegionSquares
{
    public async Task<IReadOnlyList<RegionSquare>> BuiltAsync(CancellationToken cancellationToken) =>
        await db.Regions.AsNoTracking().OrderBy(region => region.Id)
            .Select(region => new RegionSquare(region.Id, region.CoreSouth, region.CoreWest, region.CoreNorth, region.CoreEast))
            .ToListAsync(cancellationToken);

    public async Task<byte[]?> StreetsAsync(string regionId, CancellationToken cancellationToken)
    {
        if (await db.Regions.AsNoTracking().Where(region => region.Id == regionId).Select(region => region.StreetsKey).FirstOrDefaultAsync(cancellationToken) is not { } key
            || await blobs.FindAsync(BlobBucket.Public, key, cancellationToken) is null)
            return null;
        await using Stream stream = await blobs.OpenAsync(BlobBucket.Public, key, cancellationToken);
        using MemoryStream bytes = new();
        await stream.CopyToAsync(bytes, cancellationToken);
        return bytes.ToArray();
    }
}

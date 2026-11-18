using GSBC.ChurchApp.Features.Outreach.Maps.Api.Data;
using GSBC.ChurchApp.Features.Outreach.Maps.Contracts;
using Microsoft.EntityFrameworkCore;

namespace GSBC.ChurchApp.Features.Outreach.Maps.Api.Regions;

internal sealed class RegionSquares(OutreachMapsDbContext db) : IRegionSquares
{
    public async Task<IReadOnlyList<RegionSquare>> BuiltAsync(CancellationToken cancellationToken) =>
        await db.Regions.AsNoTracking().OrderBy(region => region.Id)
            .Select(region => new RegionSquare(region.Id, region.CoreSouth, region.CoreWest, region.CoreNorth, region.CoreEast))
            .ToListAsync(cancellationToken);
}

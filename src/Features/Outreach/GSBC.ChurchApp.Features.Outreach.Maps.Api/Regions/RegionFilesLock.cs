using GSBC.ChurchApp.Features.Outreach.Maps.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace GSBC.ChurchApp.Features.Outreach.Maps.Api.Regions;

internal sealed class RegionFilesLock : IAsyncDisposable
{
    private const long Key = 0x6773_6263_7265_6766;
    private readonly OutreachMapsDbContext _db;

    private RegionFilesLock(OutreachMapsDbContext db) => _db = db;

    public static async Task<RegionFilesLock> TakeAsync(OutreachMapsDbContext db, CancellationToken cancellationToken)
    {
        await db.Database.OpenConnectionAsync(cancellationToken);
        await db.Database.ExecuteSqlAsync($"SELECT pg_advisory_lock({Key})", cancellationToken);
        return new RegionFilesLock(db);
    }

    public async ValueTask DisposeAsync() =>
        await _db.Database.ExecuteSqlAsync($"SELECT pg_advisory_unlock({Key})", CancellationToken.None);
}

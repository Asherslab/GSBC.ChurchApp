using Grpc.Core;
using GSBC.ChurchApp.Features.Outreach.Api.Data;
using GSBC.ChurchApp.Features.Outreach.Contracts;
using GSBC.ChurchApp.Platform.Common;
using Microsoft.EntityFrameworkCore;

namespace GSBC.ChurchApp.Features.Outreach.Api;

internal sealed class OutreachOldRecords(
    OutreachDbContext db,
    OutreachPublisher publisher,
    OutreachSettingsStore settingsStore,
    OutreachMinistries ministries,
    OutreachNames names,
    TimeProvider time)
{
    public async Task<OldRecordBatch> MarkAsync(Guid by, OldRecordsMark mark, CancellationToken cancellationToken)
    {
        await ministries.CheckAsync(mark.MinistryId, cancellationToken);
        Guid id = Guid.TryParse(mark.Id, out Guid given) && given != Guid.Empty ? given : Guid.CreateVersion7();
        if (await db.Batches.AsNoTracking().FirstOrDefaultAsync(found => found.Id == id, cancellationToken) is { } done)
            return OutreachViews.Batch(done, await names.ShortAsync(done.EnteredBy, cancellationToken));
        DateTime now = Now;
        List<Stretch> stretches = mark.Stretches.Where(OutreachRules.IsValid).ToList();
        if (OldRecordRules.WhyNot(mark, stretches.Count, ChurchTime.DayOf(now)) is { } why)
            throw Invalid(why);
        if (!Guid.TryParse(mark.Campaign, out Guid campaign) || !await db.Campaigns.AnyAsync(found => found.Id == campaign, cancellationToken))
            throw Invalid("Choose the campaign the old records are for.");

        DateOnly on = OutreachRules.DateOf(mark.On)!.Value;
        DateTime at = OldRecordRules.At(on);
        BatchRecord batch = new()
        {
            Id = id, Name = OutreachRules.Clip(mark.Name, OutreachRules.LongestName), CampaignId = campaign, On = on,
            AreaLats = [.. mark.Area.Select(point => point.Lat)], AreaLngs = [.. mark.Area.Select(point => point.Lng)],
            Stretches = stretches.Count, Letterboxes = stretches.Sum(stretch => stretch.Letterboxes), EnteredBy = by, EnteredAt = now,
        };
        db.Batches.Add(batch);
        foreach (Stretch stretch in stretches)
            db.Coverage.Add(new CoverageRecord
            {
                CampaignId = campaign, Region = stretch.Region, RegionVersion = stretch.RegionVersion, Street = stretch.Street, Side = stretch.Side,
                From = stretch.From, To = stretch.To, MiddleLat = stretch.Middle.Lat, MiddleLng = stretch.Middle.Lng, Metres = stretch.Metres,
                Letterboxes = stretch.Letterboxes, At = at, Source = CoverageSource.OldRecords, BatchId = id,
            });
        if (mark.SaveArea && OutreachRules.IsAPolygon(mark.Area))
            db.Areas.Add(new AreaRecord
            {
                Id = Guid.CreateVersion7(), Name = batch.Name, AreaLats = batch.AreaLats, AreaLngs = batch.AreaLngs,
                Note = $"From old records of {OutreachRules.Format(on)}", ChangedAt = now,
            });
        await publisher.StreetsAsync(campaign, stretches.Select(stretch => stretch.Street), await settingsStore.GetAsync(cancellationToken), now, cancellationToken);
        await publisher.DeskAsync("old-records", id, now, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        return OutreachViews.Batch(batch, await names.ShortAsync(by, cancellationToken));
    }

    public async Task<OldRecordBatches> BatchesAsync(string ministryId, CancellationToken cancellationToken)
    {
        await ministries.CheckAsync(ministryId, cancellationToken);
        List<BatchRecord> batches = await db.Batches.AsNoTracking().OrderByDescending(batch => batch.On).ThenByDescending(batch => batch.EnteredAt)
            .ToListAsync(cancellationToken);
        IReadOnlyDictionary<Guid, string> known = await names.OfAsync(batches.Select(batch => batch.EnteredBy), cancellationToken);
        return new OldRecordBatches { Batches = [.. batches.Select(batch => OutreachViews.Batch(batch, OutreachNames.Short(batch.EnteredBy, known)))] };
    }

    public async Task DeleteAsync(ThingRef thing, CancellationToken cancellationToken)
    {
        await ministries.CheckAsync(thing.MinistryId, cancellationToken);
        if (!Guid.TryParse(thing.Id, out Guid id) || await db.Batches.FirstOrDefaultAsync(found => found.Id == id, cancellationToken) is not { } batch)
            return;
        DateTime now = Now;
        List<string> streets = await db.Coverage.Where(coverage => coverage.BatchId == id).Select(coverage => coverage.Street).Distinct().ToListAsync(cancellationToken);
        await db.Coverage.Where(coverage => coverage.BatchId == id).ExecuteDeleteAsync(cancellationToken);
        db.Batches.Remove(batch);
        await publisher.StreetsAsync(batch.CampaignId, streets, await settingsStore.GetAsync(cancellationToken), now, cancellationToken);
        await publisher.DeskAsync("old-records", id, now, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
    }

    private DateTime Now => time.GetUtcNow().UtcDateTime;

    private static RpcException Invalid(string message) => new(new Status(StatusCode.InvalidArgument, message));
}

internal static class OldRecordRules
{
    private const int MostStretches = 20_000;
    private static readonly DateOnly Earliest = new(2000, 1, 1);

    public static string? WhyNot(OldRecordsMark mark, int stretches, DateOnly today) =>
        OutreachRules.Clip(mark.Name, OutreachRules.LongestName).Length == 0 ? "Name the old records, so they can be found and taken away again."
        : OutreachRules.DateOf(mark.On) is not { } on || on > today || on < Earliest ? "Choose the day they were done, in the past."
        : stretches == 0 ? "Choose the streets that were done."
        : stretches > MostStretches ? $"Mark up to {MostStretches:N0} street sides at once."
        : mark.Area.Count > 0 && !OutreachRules.IsAPolygon(mark.Area) ? "Draw the area with at least three points."
        : null;

    public static DateTime At(DateOnly on) => ChurchTime.ToUtc(on.ToDateTime(new TimeOnly(12, 0)));
}

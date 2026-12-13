using GSBC.ChurchApp.Features.Outreach.Api.Data;
using GSBC.ChurchApp.Features.Outreach.Contracts;
using GSBC.ChurchApp.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace GSBC.ChurchApp.Features.Outreach.Api.Tests;

[Integration("Coverage is stored per campaign and its feed rows are rebuilt from the stored coverage when walks, expiry and the rest period change it")]
public sealed class CoverageTests : OutreachHost
{
    [Fact]
    public async Task AWalkCarryingTwoCampaignsCoversEachAndOneCampaignsWalkLeavesTheOtherOpen()
    {
        string carols = await CampaignAsync("Carols 2026");
        await WalkAsync(walking => walking.RecordAsync(Phone, null,
            Piece(Guid.NewGuid().ToString(), 0, [Side("1/2/3")], 400, TimeSpan.FromMinutes(10), General, carols), Cancel));
        await WalkAsync(walking => walking.RecordAsync(Phone, null,
            Piece(Guid.NewGuid().ToString(), 0, [Side("4/5/6")], 400, TimeSpan.FromMinutes(10), carols), Cancel));

        List<StreetCoverage> streets = await FeedAsync<StreetCoverage>(OutreachFeeds.Coverage);
        Assert.Equal(["1/2/3"], streets.Where(street => street.Campaign == General).Select(street => street.Street));
        Assert.Equal(["1/2/3", "4/5/6"], streets.Where(street => street.Campaign == carols).Select(street => street.Street).Order());
    }

    [Fact]
    public async Task AWalkCutShortStillCountsWhatWasSentAndARepeatedPieceIsStoredOnce()
    {
        string walk = Guid.NewGuid().ToString();
        WalkPiece first = Piece(walk, 0, [Side("1/2/3", letterboxes: 12)], 300, TimeSpan.FromMinutes(10));
        await WalkAsync(walking => walking.RecordAsync(Phone, null, first, Cancel));
        await WalkAsync(walking => walking.RecordAsync(Phone, null, first, Cancel));

        WalkRecord recorded = Assert.Single(await RecordsAsync(db => db.Walks));
        Assert.False(recorded.Ended);
        Assert.Equal(12, recorded.Letterboxes);
        Assert.Equal(300, recorded.Metres);
        Assert.Single(await FeedAsync<StreetCoverage>(OutreachFeeds.Coverage));
    }

    [Fact]
    public async Task AnImplausibleWalkIsKeptButCoversNothing()
    {
        await WalkAsync(walking => walking.RecordAsync(Phone, null,
            Piece(Guid.NewGuid().ToString(), 0, [Side("1/2/3", metres: 5000)], 5000, TimeSpan.FromMinutes(5)), Cancel));

        WalkRecord recorded = Assert.Single(await RecordsAsync(db => db.Walks));
        Assert.NotEmpty(recorded.Doubtful);
        Assert.Equal(5000, recorded.Metres);
        Assert.Empty(await FeedAsync<StreetCoverage>(OutreachFeeds.Coverage));
    }

    [Fact]
    public async Task AStreetSentAgainAsItGrowsCountsOnceAndNoJunkMailComesOff()
    {
        string walk = Guid.NewGuid().ToString();
        Stretch firstHalf = Side("1/2/3", metres: 150, letterboxes: 6);
        firstHalf.To = 500;
        await WalkAsync(walking => walking.RecordAsync(Phone, null, Piece(walk, 1, [firstHalf], 160, TimeSpan.FromMinutes(3)), Cancel));
        Clock.Advance(TimeSpan.FromMinutes(2));
        WalkPiece wholeStreet = Piece(walk, 2, [Side("1/2/3", metres: 300, letterboxes: 12)], 150, TimeSpan.FromMinutes(5));
        wholeStreet.NotDelivered = 2;
        await WalkAsync(walking => walking.RecordAsync(Phone, null, wholeStreet, Cancel));

        WalkRecord recorded = Assert.Single(await RecordsAsync(db => db.Walks));
        Assert.Empty(recorded.Doubtful);
        Assert.Equal(10, recorded.Letterboxes);
        Assert.Equal(310, recorded.Metres);
        Assert.Equal(OutreachRules.WholeStreet, Assert.Single(await RecordsAsync(db => db.Coverage)).To);
    }

    [Fact]
    public async Task AWalkMarkedDoubtfulForStreetsSentAgainIsRepaired()
    {
        Guid walk = Guid.CreateVersion7();
        DateTime started = Clock.GetUtcNow().UtcDateTime;
        Guid general = Guid.Parse(General);
        await WithAsync(async provider =>
        {
            OutreachDbContext db = provider.GetRequiredService<OutreachDbContext>();
            db.Walks.Add(new WalkRecord
            {
                Id = walk, InstallId = Phone, UserId = Staff, Campaigns = [general], StartedAt = started, LastAt = started.AddMinutes(30), Metres = 1700,
                Letterboxes = 20, Doubtful = WalkCoverage.ResentStreetsMarkedDoubtful,
            });
            db.WalkPieces.AddRange(
                new WalkPieceRecord { WalkId = walk, Seq = 1, At = started.AddMinutes(10), Metres = 1700, Counted = true, Letterboxing = true },
                new WalkPieceRecord { WalkId = walk, Seq = 2, At = started.AddMinutes(30), Metres = 400, Counted = false, Letterboxing = true });
            db.Coverage.AddRange(
                Covered(walk, general, 0, 500, 8, started),
                Covered(walk, general, 0, OutreachRules.WholeStreet, 12, started.AddMinutes(5)));
            db.Skips.Add(new SkipRecord { Id = Guid.NewGuid(), Kind = SkipKind.NoJunkMail, InstallId = Phone, Street = "1/2/3", Side = StreetSide.Left, Along = 700, At = started.AddMinutes(20) });
            await db.SaveChangesAsync(Cancel);
        });

        await KeepAsync();

        WalkRecord repaired = Assert.Single(await RecordsAsync(db => db.Walks));
        Assert.Empty(repaired.Doubtful);
        Assert.Equal(2100, repaired.Metres);
        Assert.Equal(11, repaired.Letterboxes);
        Assert.Single(await RecordsAsync(db => db.Coverage));
        Assert.True(Assert.Single(await FeedAsync<YourWalk>(OutreachFeeds.Mine)).Counted);
    }

    private static CoverageRecord Covered(Guid walk, Guid campaign, int from, int to, int letterboxes, DateTime at) => new()
    {
        CampaignId = campaign, WalkId = walk, Region = "church-area", RegionVersion = 1, Street = "1/2/3", Side = StreetSide.Left, From = from, To = to,
        Metres = (to - from) / 4, Letterboxes = letterboxes, At = at, MiddleLat = -27.35, MiddleLng = 152.97,
    };

    [Fact]
    public async Task CoverageLeavesTheFeedOnceTheRestPeriodFromSettingsHasPassed()
    {
        OutreachSettings settings = OutreachDefaults.Settings();
        settings.RestDays = 7;
        await PlanAsync(planning => planning.SaveSettingsAsync(Staff, new SettingsSave { Settings = settings }, Cancel));
        await WalkAsync(walking => walking.RecordAsync(Phone, null,
            Piece(Guid.NewGuid().ToString(), 0, [Side("1/2/3")], 300, TimeSpan.FromMinutes(10)), Cancel));

        Clock.Advance(TimeSpan.FromDays(6));
        await KeepAsync();
        Assert.Single(await FeedAsync<StreetCoverage>(OutreachFeeds.Coverage));

        Clock.Advance(TimeSpan.FromDays(2));
        await KeepAsync();
        Assert.Empty(await FeedAsync<StreetCoverage>(OutreachFeeds.Coverage));
    }

    [Fact]
    public async Task ExpiringAnAreaOpensItsStreetsInThatCampaignOnly()
    {
        string carols = await CampaignAsync("Carols 2026");
        await WalkAsync(walking => walking.RecordAsync(Phone, null,
            Piece(Guid.NewGuid().ToString(), 0, [Side("1/2/3")], 300, TimeSpan.FromMinutes(10), General, carols), Cancel));

        Expired expired = await ReviewAsync(review => review.ExpireAsync(new ExpireCoverage
        {
            Campaign = General,
            Area = [new GeoPoint { Lat = -27.3, Lng = 152.9 }, new GeoPoint { Lat = -27.3, Lng = 153.0 }, new GeoPoint { Lat = -27.4, Lng = 153.0 }, new GeoPoint { Lat = -27.4, Lng = 152.9 }],
        }, Cancel));

        Assert.Equal(1, expired.Stretches);
        Assert.Equal([carols], (await FeedAsync<StreetCoverage>(OutreachFeeds.Coverage)).Select(street => street.Campaign));
    }

    [Fact]
    public async Task UndoingAnExpiryPutsBackOnlyWhatThatExpiryOpened()
    {
        await WalkAsync(walking => walking.RecordAsync(Phone, null,
            Piece(Guid.NewGuid().ToString(), 0, [Side("1/2/3"), Side("4/5/6")], 600, TimeSpan.FromMinutes(20)), Cancel));
        Expired first = await ReviewAsync(review => review.ExpireAsync(new ExpireCoverage { Campaign = General, Stretches = [Side("1/2/3")] }, Cancel));
        Clock.Advance(TimeSpan.FromMinutes(1));
        await ReviewAsync(review => review.ExpireAsync(new ExpireCoverage { Campaign = General, Stretches = [Side("4/5/6")] }, Cancel));
        Assert.Empty(await FeedAsync<StreetCoverage>(OutreachFeeds.Coverage));

        Expired undone = await ReviewAsync(review => review.UndoExpiryAsync(new ExpiryUndo { Campaign = General, At = first.At }, Cancel));

        Assert.Equal(1, undone.Stretches);
        Assert.Equal(["1/2/3"], (await FeedAsync<StreetCoverage>(OutreachFeeds.Coverage)).Select(street => street.Street));
    }

    [Fact]
    public async Task ACampaignWithDaysToComeCantBeDeletedAndDeletingOneKeepsItsHistory()
    {
        string carols = await CampaignAsync("Carols 2026");
        await WalkAsync(walking => walking.RecordAsync(Phone, null,
            Piece(Guid.NewGuid().ToString(), 0, [Side("1/2/3")], 300, TimeSpan.FromMinutes(10), carols), Cancel));
        string day = Guid.NewGuid().ToString();
        DateTime starts = Clock.GetUtcNow().UtcDateTime.AddDays(3);
        await PlanAsync(planning => planning.SaveDayAsync(new DaySave { Day = new OutreachDay { Id = day, Campaign = carols, StartsAt = starts, EndsAt = starts.AddHours(3) } }, Cancel));

        CampaignDeletion blocked = await WithAsync(provider => provider.GetRequiredService<OutreachPlanning>().CampaignDeletionAsync(new ThingRef { Id = carols }, Cancel));
        Assert.NotEmpty(blocked.WhyNot);

        await PlanAsync(planning => planning.DeleteDayAsync(new ThingRef { Id = day }, Cancel));
        await PlanAsync(planning => planning.DeleteCampaignAsync(new ThingRef { Id = carols }, Cancel));

        Assert.Empty(await FeedAsync<StreetCoverage>(OutreachFeeds.Coverage));
        Assert.Single(await RecordsAsync(db => db.Coverage));
        Assert.Equal([Guid.Parse(carols)], Assert.Single(await RecordsAsync(db => db.Walks)).Campaigns);
        await KeepAsync();
        Assert.Equal([General], (await FeedAsync<Campaign>(OutreachFeeds.Campaigns)).Select(campaign => campaign.Id));
        Assert.Empty(await FeedAsync<StreetCoverage>(OutreachFeeds.Coverage));
        Totals totals = await ReviewAsync(review => review.TotalsAsync(new TotalsQuery { By = TotalsBy.Campaign }, Cancel));
        Assert.Equal("Carols 2026, deleted", Assert.Single(totals.Rows).Label);
    }
}

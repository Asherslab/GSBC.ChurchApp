using GSBC.ChurchApp.Features.Outreach.Api.Data;
using GSBC.ChurchApp.Features.Outreach.Contracts;
using GSBC.ChurchApp.Features.Outreach.Maps.Contracts;
using GSBC.ChurchApp.Features.Outreach.Routing;
using GeoPoint = GSBC.ChurchApp.Features.Outreach.Contracts.GeoPoint;
using Stretch = GSBC.ChurchApp.Features.Outreach.Contracts.Stretch;
using GSBC.ChurchApp.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace GSBC.ChurchApp.Features.Outreach.Api.Tests;

[Integration("Old records, goals, campaign areas and the prayer list are stored in Postgres and reach the feeds the phone reads")]
public sealed class V2RecordsTests : OutreachHost
{
    private static readonly List<GeoPoint> Square =
        [new() { Lat = -27.3, Lng = 152.9 }, new() { Lat = -27.3, Lng = 153.0 }, new() { Lat = -27.4, Lng = 153.0 }, new() { Lat = -27.4, Lng = 152.9 }];

    private Task<OldRecordBatch> MarkAsync(string on, params Stretch[] stretches) =>
        WithAsync(provider => provider.GetRequiredService<OutreachOldRecords>().MarkAsync(Staff,
            new OldRecordsMark { Id = Guid.NewGuid().ToString(), Campaign = General, On = on, Name = "Albany Creek", Stretches = [.. stretches], Area = Square, SaveArea = true },
            Cancel));

    [Fact]
    public async Task OldRecordsCountAsCoverageOnTheirDayAndDeletingABatchTakesExactlyThatBatch()
    {
        People.Names[Staff] = "Sam Smith";
        OldRecordBatch recent = await MarkAsync("2026-10-01", Side("1/2/3", letterboxes: 30));
        await MarkAsync("2025-03-01", Side("4/5/6", letterboxes: 40));
        await WalkAsync(walking => walking.RecordAsync(Phone, null, Piece(Guid.NewGuid().ToString(), 0, [Side("1/2/3")], 300, TimeSpan.FromMinutes(10)), Cancel));

        StreetCoverage street = Assert.Single(await FeedAsync<StreetCoverage>(OutreachFeeds.Coverage));
        Assert.Equal("1/2/3", street.Street);
        Assert.Equal(("Albany Creek", 30, "Sam S."), (recent.Name, recent.Letterboxes, recent.EnteredBy));
        Assert.Equal(2, (await RecordsAsync(db => db.Areas)).Count);

        await WithAsync(provider => provider.GetRequiredService<OutreachOldRecords>().DeleteAsync(new ThingRef { Id = recent.Id }, Cancel));

        List<CoverageRecord> left = await RecordsAsync(db => db.Coverage);
        Assert.Equal([CoverageSource.Casual, CoverageSource.OldRecords], left.Select(row => row.Source).Order());
        Assert.Equal(CoverageSource.Casual, Assert.Single(Assert.Single(await FeedAsync<StreetCoverage>(OutreachFeeds.Coverage)).Stretches).Source);
        Assert.Single(await RecordsAsync(db => db.Batches));
    }

    [Fact]
    public async Task ACampaignsRegionsAreTheSquaresItsAreaTouches()
    {
        Squares.Built.AddRange([new RegionSquare("near", -27.35, 152.95, -27.25, 153.05), new RegionSquare("far", -26, 150, -25.9, 150.1)]);
        string carols = Guid.CreateVersion7().ToString();

        await PlanAsync(planning => planning.SaveCampaignAsync(new CampaignSave { Campaign = new Campaign { Id = carols, Name = "Carols", Area = Square, Regions = ["far"] } }, Cancel));

        Assert.Equal(["near"], (await FeedAsync<Campaign>(OutreachFeeds.Campaigns)).Single(campaign => campaign.Id == carols).Regions);
    }

    [Fact]
    public async Task ANumberGoalIsWorkedOutByTheKeepingJobAndPublished()
    {
        await WithAsync(provider => provider.GetRequiredService<OutreachGoals>().SaveGoalAsync(new GoalSave
        {
            Goal = new Goal { Name = "Summer", Counts = GoalCounts.Tracts, Target = 100, StartsOn = "2026-11-01", TargetOn = "2027-02-01" },
        }, Cancel));
        await WalkAsync(walking => walking.RecordAsync(Phone, null, Piece(Guid.NewGuid().ToString(), 0, [Side("1/2/3", letterboxes: 20)], 300, TimeSpan.FromMinutes(10)), Cancel));
        await WithAsync(provider => provider.GetRequiredService<OutreachLogs>().RecordAsync(Phone, null,
            new LoggedOutreach { Id = Guid.NewGuid().ToString(), Campaign = General, On = "2026-11-13", Tracts = 5 }, Cancel));

        await KeepAsync();

        GoalStanding standing = Assert.Single(await FeedAsync<Goal>(OutreachFeeds.Goals)).Standing!;
        Assert.Equal((25, 0.25), (standing.Counted, standing.Share));
        Assert.Equal("2026-12-23", standing.OnPaceFor);
    }

    [Fact]
    public async Task AnAreaGoalCountsTheLetterboxesWalkedInsideItFromTheRegionsStreets()
    {
        byte[] bytes = await File.ReadAllBytesAsync(Path.Combine(AppContext.BaseDirectory, "Fixtures", "albany-creek.streets"), Cancel);
        StreetGraph graph = StreetGraphFile.Read(bytes);
        string region = graph.Region.Id;
        GeoBounds core = graph.Region.Core;
        Squares.Built.Add(new RegionSquare(region, core.South, core.West, core.North, core.East));
        Squares.Streets[region] = bytes;
        (int street, LetterboxRange homes) = Enumerable.Range(0, graph.StreetCount)
            .Select(index => (index, graph.Letterboxes(index, Routing.Side.Left))).First(pair => pair.Item2.Count >= 5 && graph.Street(pair.index).CanDeliver);
        GSBC.ChurchApp.Features.Outreach.Routing.GeoPoint middle = graph.Projection.ToGeo(graph.PointAt(street, 0.5));
        List<GeoPoint> around =
        [
            new() { Lat = middle.Lat - 0.004, Lng = middle.Lon - 0.004 }, new() { Lat = middle.Lat - 0.004, Lng = middle.Lon + 0.004 },
            new() { Lat = middle.Lat + 0.004, Lng = middle.Lon + 0.004 }, new() { Lat = middle.Lat + 0.004, Lng = middle.Lon - 0.004 },
        ];
        await WithAsync(provider => provider.GetRequiredService<OutreachGoals>().SaveGoalAsync(new GoalSave
        {
            Goal = new Goal { Name = "Around the church", Area = around, StartsOn = "2026-11-01" },
        }, Cancel));
        Stretch walked = Side(graph.KeyOf(street).ToString(), letterboxes: homes.Count);
        walked.Region = region;

        await WalkAsync(walking => walking.RecordAsync(Phone, null, Piece(Guid.NewGuid().ToString(), 0, [walked], 300, TimeSpan.FromMinutes(10)), Cancel));
        await KeepAsync();

        GoalStanding standing = Assert.Single(await FeedAsync<Goal>(OutreachFeeds.Goals)).Standing!;
        Assert.Equal([region], Assert.Single(await FeedAsync<Goal>(OutreachFeeds.Goals)).Regions);
        Assert.InRange(standing.AreaLetterboxesDone, 1, homes.Count);
        Assert.True(standing.AreaLetterboxes > standing.AreaLetterboxesDone);
        Assert.Equal((double)standing.AreaLetterboxesDone / standing.AreaLetterboxes, standing.Share, 6);
    }

    [Fact]
    public async Task APrayerPointIsOnTheListUntilRetiredAndAnEditKeepsItsPlace()
    {
        string id = Guid.NewGuid().ToString();
        Conversation said = new() { Id = id, Campaign = General, FirstName = "Jo", PrayerPoint = "Her mum", Happened = [WhatHappened.PrayedWithThem] };
        await TalkAsync(conversations => conversations.RecordAsync(Phone, null, said, Cancel));
        Assert.Equal("Jo", Assert.Single(await FeedAsync<PrayerPoint>(OutreachFeeds.Prayer)).FirstName);

        await TalkAsync(conversations => conversations.ChangeAsync(Staff, new PrayerPointChange { Mark = new PrayerPointMark { Id = id, Retired = true } }, Cancel));
        Assert.Empty(await FeedAsync<PrayerPoint>(OutreachFeeds.Prayer));
        Assert.Single((await TalkAsync(conversations => conversations.RetiredAsync("", Cancel))).Points);

        await TalkAsync(conversations => conversations.MarkOwnAsync(Phone, null, new PrayerPointMark { Id = id }, Cancel));
        await KeepAsync();
        Assert.Single(await FeedAsync<PrayerPoint>(OutreachFeeds.Prayer));

        Clock.Advance(TimeSpan.FromDays(200));
        await KeepAsync();
        Assert.Empty(await FeedAsync<PrayerPoint>(OutreachFeeds.Prayer));
        Assert.Single(await RecordsAsync(db => db.Conversations));
    }
}

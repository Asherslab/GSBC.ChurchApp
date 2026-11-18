using GSBC.ChurchApp.Features.Outreach.Api.Data;
using GSBC.ChurchApp.Features.Outreach.Contracts;
using GSBC.ChurchApp.Platform.Data;
using GSBC.ChurchApp.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace GSBC.ChurchApp.Features.Outreach.Api.Tests;

[Integration("The keeping job deletes no history: it only takes things off the phones' feeds")]
public sealed class KeepingTests : OutreachHost
{
    private static AddressPoint Door(uint key) => new() { AddressKey = key, Region = "church-area", Street = "1/2/3", Along = 400, Point = new GeoPoint { Lat = -27.35, Lng = 152.97 } };

    [Fact]
    public async Task YearsLaterEverythingWalkersRecordedIsStillThere()
    {
        await WalkAsync(walking => walking.RecordAsync(Phone, null, Piece(Guid.NewGuid().ToString(), 0, [Side("1/2/3")], 300, TimeSpan.FromMinutes(10)), Cancel));
        await WalkAsync(walking => walking.DoorAsync(Phone, null, new DoorOutcome { Id = Guid.NewGuid().ToString(), Address = Door(1), Outcome = DoorOutcomeKind.NoAnswer }, Cancel));
        string followUp = Guid.NewGuid().ToString();
        await WalkAsync(walking => walking.DoorAsync(Phone, null, new DoorOutcome
        {
            Id = followUp, Address = Door(2), Outcome = DoorOutcomeKind.FollowUp, Consent = true, FirstName = "Jo", Contact = "0400 000 000",
        }, Cancel));
        await TalkAsync(conversations => conversations.FollowUpDoneAsync(new FollowUpDone { Id = followUp, Done = true }, Cancel));
        string mark = Guid.NewGuid().ToString();
        await WalkAsync(walking => walking.NoJunkMailAsync(Phone, null, new NoJunkMail { Id = mark, Address = Door(3) }, Cancel));

        Clock.Advance(TimeSpan.FromDays(3 * 365));
        await KeepAsync();

        Assert.Single(await RecordsAsync(db => db.Coverage));
        Assert.Single(await RecordsAsync(db => db.Doors));
        ConversationRecord kept = Assert.Single(await RecordsAsync(db => db.Conversations));
        Assert.Equal("0400 000 000", kept.Contact);
        Assert.NotNull(Assert.Single(await RecordsAsync(db => db.Skips)).LapsedAt);
        Assert.Empty(await FeedAsync<Skip>(OutreachFeeds.Skips));
        Assert.Empty(await FeedAsync<StreetCoverage>(OutreachFeeds.Coverage));
    }

    [Fact]
    public async Task FollowUpsNeverReachAPhoneAndOldLeaderboardsAndFollowUpsLeaveThem()
    {
        await WithAsync(async provider =>
        {
            OutreachDbContext db = provider.GetRequiredService<OutreachDbContext>();
            db.FeedChanges.Add(new FeedChangeRecord { Feed = OutreachFeeds.Leaderboards, RecordId = General, Version = 1, Payload = [1] });
            db.FeedChanges.Add(new FeedChangeRecord { Feed = OutreachFeeds.FollowUps, RecordId = $"church/{Guid.NewGuid()}", Version = 1, Payload = [1] });
            db.FeedChanges.Add(new FeedChangeRecord { Feed = OutreachFeeds.Mine, RecordId = $"counting/{Staff}", ScopeId = Staff.ToString(), Version = 1, Payload = [1] });
            await db.SaveChangesAsync(Cancel);
        });
        await WalkAsync(walking => walking.DoorAsync(Phone, Staff, new DoorOutcome
        {
            Id = Guid.NewGuid().ToString(), Address = Door(2), Outcome = DoorOutcomeKind.FollowUp, Consent = true, FirstName = "Jo", Contact = "0400 000 000",
        }, Cancel));

        await KeepAsync();
        await KeepAsync();

        Assert.Empty(await LiveRowsAsync(OutreachFeeds.Leaderboards));
        Assert.Empty(await LiveRowsAsync(OutreachFeeds.FollowUps));
        Conversation mine = Assert.Single(await FeedAsync<Conversation>(OutreachFeeds.Mine));
        Assert.True(mine.FollowUpWanted);
        Assert.Empty(mine.Contact);
        Assert.Equal(1, await WithAsync(provider => provider.GetRequiredService<OutreachDbContext>().FeedChanges.CountAsync(change => change.Feed == OutreachFeeds.Leaderboards && change.Deleted, Cancel)));
    }

    [Fact]
    public async Task AWalkWithLetterboxingOffCountsItsDistanceButMarksNoStreet()
    {
        WalkPiece piece = Piece(Guid.NewGuid().ToString(), 0, [Side("1/2/3")], 900, TimeSpan.FromMinutes(15));
        (piece.Letterboxing, piece.Tracts, piece.Freeform, piece.Driven) = (false, 4, true, 3000);

        await WalkAsync(walking => walking.RecordAsync(Phone, null, piece, Cancel));

        WalkRecord walk = Assert.Single(await RecordsAsync(db => db.Walks));
        Assert.Equal((900, 0, 0, 4, true, 3000), (walk.Metres, walk.LetterboxingMetres, walk.Letterboxes, walk.Tracts, walk.Freeform, walk.DrivenMetres));
        Assert.Empty(await RecordsAsync(db => db.Coverage));
    }
}

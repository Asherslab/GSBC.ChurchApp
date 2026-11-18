using GSBC.ChurchApp.Features.Outreach.Contracts;
using GSBC.ChurchApp.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace GSBC.ChurchApp.Features.Outreach.Api.Tests;

[Integration("A walker's history and what they told us, and forgetting a deleted account across walks, conversations, logs, claims and feeds")]
public sealed class PeopleTests : OutreachHost
{
    private static readonly Guid Walker = Guid.CreateVersion7();

    [Fact]
    public async Task DeletingAnAccountKeepsWhatTheyDidAndForgetsWhoDidIt()
    {
        People.Names[Walker] = "Sam Smith";
        await WalkAsync(walking => walking.RecordAsync(Phone, Walker,
            Piece(Guid.NewGuid().ToString(), 0, [Side("1/2/3")], 300, TimeSpan.FromMinutes(10)), Cancel));
        string talk = Guid.NewGuid().ToString();
        await TalkAsync(conversations => conversations.RecordAsync(Phone, Walker,
            new Conversation { Id = talk, Campaign = General, FirstName = "Jo", PrayerPoint = "Her new job" }, Cancel));
        await WithAsync(provider => provider.GetRequiredService<OutreachLogs>().RecordAsync(Phone, Walker,
            new LoggedOutreach { Id = Guid.NewGuid().ToString(), Campaign = General, On = "2026-11-14", Tracts = 6 }, Cancel));
        await KeepAsync();
        Assert.Equal(3, (await LiveRowsAsync(OutreachFeeds.Mine)).Count);
        Assert.Equal("Sam S.", Assert.Single(await FeedAsync<PrayerPoint>(OutreachFeeds.Prayer)).WrittenBy);
        Assert.Single(await RecordsAsync(db => db.Names));

        await WithAsync(provider => provider.GetRequiredService<OutreachPersonData>().ForgetAsync(Walker, Cancel));

        Assert.Empty(await LiveRowsAsync(OutreachFeeds.Mine));
        Assert.Null(Assert.Single(await RecordsAsync(db => db.Walks)).UserId);
        Assert.Null(Assert.Single(await RecordsAsync(db => db.Conversations)).UserId);
        Assert.Equal(6, Assert.Single(await RecordsAsync(db => db.Logs)).Tracts);
        Assert.Empty(await RecordsAsync(db => db.Names));
        PrayerPoint point = Assert.Single(await FeedAsync<PrayerPoint>(OutreachFeeds.Prayer));
        Assert.Equal(("Her new job", ""), (point.Point, point.WrittenBy));
        Assert.Single(await FeedAsync<StreetCoverage>(OutreachFeeds.Coverage));
    }

    [Fact]
    public async Task ARouteClaimIsForgottenWithItsAccount()
    {
        string campaign = General;
        string day = Guid.NewGuid().ToString();
        string route = Guid.NewGuid().ToString();
        DateTime starts = Clock.GetUtcNow().UtcDateTime.AddHours(1);
        await PlanAsync(planning => planning.SaveDayAsync(new DaySave
            { Day = new OutreachDay { Id = day, Campaign = campaign, StartsAt = starts, EndsAt = starts.AddHours(3), Published = true } }, Cancel));
        await PlanAsync(planning => planning.SaveRouteAsync(new RouteSave { Route = new DayRoute { Id = route, DayId = day, Stretches = [Side("1/2/3")] } }, Cancel));
        await WalkAsync(walking => walking.ClaimAsync(Phone, Walker, new ClaimSend { Id = Guid.NewGuid().ToString(), RouteId = route, FirstName = "Sam" }, Cancel));
        Assert.Single(await FeedAsync<Claim>(OutreachFeeds.Claims));

        await WithAsync(provider => provider.GetRequiredService<OutreachPersonData>().ForgetAsync(Walker, Cancel));

        Assert.Empty(await FeedAsync<Claim>(OutreachFeeds.Claims));
        Assert.Empty(await RecordsAsync(db => db.Claims));
    }
}

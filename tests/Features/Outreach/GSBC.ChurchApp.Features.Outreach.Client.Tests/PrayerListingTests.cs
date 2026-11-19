using GSBC.ChurchApp.Features.Outreach.Client.Phone;
using GSBC.ChurchApp.Features.Outreach.Contracts;

namespace GSBC.ChurchApp.Features.Outreach.Client.Tests;

public sealed class PrayerListingTests
{
    private static readonly DateTime Now = new(2026, 11, 18, 9, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void APointSyncedForTwoMinistriesShowsOnceNewestFirstAndKnowsWhichAreYours()
    {
        PrayerPoint older = Point("a", Now.AddDays(-3));
        PrayerPoint newer = Point("b", Now.AddHours(-1));

        IReadOnlyList<PrayerLine> lines = PrayerListing.Of([older, newer, Point("a", Now.AddDays(-3))], new HashSet<string> { "a" }, []);

        Assert.Equal(["b", "a"], lines.Select(line => line.Id));
        Assert.Equal([false, true], lines.Select(line => line.Yours));
    }

    [Fact]
    public void RetiringYourOwnTakesItOffAtOnceAndWaitsUntilTheListNoLongerHasIt()
    {
        PrayerPoint point = Point("a", Now.AddDays(-1));
        List<PendingPrayerMark> pending = [new() { Id = "a", Retired = true, At = Now }];

        Assert.Empty(PrayerListing.Of([point], new HashSet<string> { "a" }, pending));
        Assert.Single(PrayerListing.Unsettled([point], pending, Now));
        Assert.Empty(PrayerListing.Unsettled([], pending, Now));
    }

    [Fact]
    public void MarkingItAnsweredShowsAsWaitingToSendUntilTheListCarriesTheAnswer()
    {
        PrayerPoint point = Point("a", Now.AddDays(-1));
        List<PendingPrayerMark> pending = [new() { Id = "a", Answered = true, Answer = "Home and well", At = Now }];

        PrayerLine line = Assert.Single(PrayerListing.Of([point], new HashSet<string> { "a" }, pending));
        Assert.True(line.Answered);
        Assert.Equal("Home and well", line.Answer);
        Assert.True(line.WaitingToSend);
        Assert.Single(PrayerListing.Unsettled([point], pending, Now));

        point.AnsweredAt = Now;
        point.Answer = "Home and well";
        Assert.Empty(PrayerListing.Unsettled([point], pending, Now));
    }

    private static PrayerPoint Point(string id, DateTime at) =>
        new() { Id = id, At = at, FirstName = "Someone", Point = "Pray for their week.", Campaign = OutreachCampaigns.GeneralId.ToString() };
}

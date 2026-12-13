using GSBC.ChurchApp.Features.Outreach.Client.Phone;
using GSBC.ChurchApp.Features.Outreach.Contracts;
using GSBC.ChurchApp.Features.Outreach.Routing;
using GSBC.ChurchApp.Features.Outreach.Routing.Tests;

namespace GSBC.ChurchApp.Features.Outreach.Client.Tests;

public sealed class KeptRoutesTests
{
    [Fact]
    public async Task TheRestIsOnlyWhatNobodyHasWalked()
    {
        Phone phone = new();
        KeptRoute kept = await KeepHalfAWalkAsync(phone);
        List<Contracts.Stretch> walked = [.. phone.Outbox.Pieces().SelectMany(piece => piece.Covered)];

        Assert.DoesNotContain(kept.Sides, side => walked.Any(stretch => stretch.Street == side.Street && (int)stretch.Side == side.Side && stretch.From < side.To && stretch.To > side.From));
        RestView before = await phone.Kept.RestAsync(kept.Id);
        Assert.Equal(RestState.Ready, before.State);
        Assert.InRange(before.Walk!.Summary.Letterboxes, 1, kept.Letterboxes);

        KeptSide taken = kept.Sides.OrderByDescending(side => side.To - side.From).First();
        phone.Feeds.Put(OutreachFeeds.Coverage, "someone-else", new StreetCoverage
        {
            Campaign = OutreachCampaigns.GeneralId.ToString(), Region = Phone.RegionId, Street = taken.Street,
            Stretches = [new Contracts.CoveredStretch { Side = StreetSide.Left, From = 0, To = OutreachRules.WholeStreet, At = phone.Clock.GetUtcNow().UtcDateTime },
                new Contracts.CoveredStretch { Side = StreetSide.Right, From = 0, To = OutreachRules.WholeStreet, At = phone.Clock.GetUtcNow().UtcDateTime }],
        }, OutreachContractsModel.Instance);
        RestView after = await phone.Kept.RestAsync(kept.Id);

        Assert.True(after.State == RestState.NothingLeft || after.Walk!.Summary.Letterboxes < before.Walk!.Summary.Letterboxes,
            "a street someone else walked since is left out of the rest");
    }

    [Fact]
    public async Task AKeptRouteWaitsAWeekThenGoes()
    {
        Phone phone = new();
        KeptRoute kept = await KeepHalfAWalkAsync(phone);
        StoppedClock clock = (StoppedClock)phone.Clock;

        clock.Now += KeptRoutes.KeptFor - TimeSpan.FromMinutes(1);
        Assert.Single(await phone.Kept.ListAsync());

        clock.Now += TimeSpan.FromMinutes(2);
        Assert.Empty(await phone.Kept.ListAsync());
        Assert.Equal(RestState.Gone, (await phone.Kept.RestAsync(kept.Id)).State);
    }

    [Fact]
    public async Task WalkingTheRestLetsTheKeptRouteGo()
    {
        Phone phone = new();
        KeptRoute kept = await KeepHalfAWalkAsync(phone);
        RestView rest = await phone.Kept.RestAsync(kept.Id);

        await phone.Walk.StartAsync(KeptRoutes.StartOf(rest));
        await phone.Walk.FinishAsync();
        string resumed = phone.Walk.Current!.Resumes;
        await phone.Walk.SaveAsync(new HashSet<int>());
        await phone.Kept.SettleAsync(resumed, null);

        Assert.Empty(await phone.Kept.ListAsync());
    }

    private static async Task<KeptRoute> KeepHalfAWalkAsync(Phone phone)
    {
        (PlannedWalk planned, WalkStart start) = await WalkSessionTests.PlanAnHourAsync(phone);
        await phone.Walk.StartAsync(start);
        List<GpsFix> track = Tracks.Walk(planned.Planner.Network, planned.Plan.Arcs, TrackStyle.InHand);
        GpsFix[] half = [.. track.Take(track.Count / 2)];
        phone.Location.Walk(half);
        WalkSessionTests.AdvanceTo(phone, half[^1].At);
        await phone.Walk.DrainAsync();
        await phone.Walk.FinishAsync();
        HashSet<int> walked = [.. phone.Walk.Progress!.Steps.Where(step => step.Share >= WalkSession.StepDoneShare).Select(step => step.Index)];
        KeptRoute rest = phone.Walk.Rest(walked)!;
        Assert.NotNull(rest);
        Assert.InRange(rest.Letterboxes, 1, planned.Summary.Letterboxes - 1);
        await phone.Walk.SaveAsync(walked);
        await phone.Kept.SettleAsync("", rest);
        return rest;
    }
}

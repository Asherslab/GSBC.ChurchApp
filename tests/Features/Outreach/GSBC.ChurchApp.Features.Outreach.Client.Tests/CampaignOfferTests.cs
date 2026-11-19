using GSBC.ChurchApp.Features.Outreach.Client.Phone;
using GSBC.ChurchApp.Features.Outreach.Contracts;
using GSBC.ChurchApp.Features.Outreach.Maps.Contracts;

namespace GSBC.ChurchApp.Features.Outreach.Client.Tests;

public sealed class CampaignOfferTests
{
    private static readonly DateOnly Today = new(2026, 12, 1);
    private static readonly GeoPoint Inside = new() { Lat = -27.345, Lng = 152.965 };
    private static readonly GeoPoint Outside = new() { Lat = -27.30, Lng = 152.90 };
    private static readonly IReadOnlySet<string> NoneDismissed = new HashSet<string>();

    [Fact]
    public void AnOngoingCampaignIsOfferedInsideItsAreaUntilItIsCarried()
    {
        Campaign carols = Carols();
        OutreachNow now = With(carols);

        Assert.Same(carols, CampaignOffer.For(now, [OutreachCampaigns.GeneralId.ToString()], Inside, Today, NoneDismissed));
        Assert.Null(CampaignOffer.For(now, [carols.Id], Inside, Today, NoneDismissed));
        Assert.Null(CampaignOffer.For(now, [], Outside, Today, NoneDismissed));
    }

    [Fact]
    public void ACampaignThatIsOverOrHasNoAreaIsNeverOffered()
    {
        Campaign over = Carols();
        over.EndsOn = "2026-11-20";
        Campaign anywhere = Carols();
        anywhere.Area = [];

        Assert.Null(CampaignOffer.For(With(over), [], Inside, Today, NoneDismissed));
        Assert.Null(CampaignOffer.For(With(anywhere), [], Inside, Today, NoneDismissed));
    }

    [Fact]
    public void ADismissedOfferStaysAwayForTheRestOfTheDayOnly()
    {
        Campaign carols = Carols();
        string saved = CampaignOffer.Dismiss(null, Today, carols.Id);

        Assert.Null(CampaignOffer.For(With(carols), [], Inside, Today, CampaignOffer.DismissedOn(saved, Today)));
        Assert.Same(carols, CampaignOffer.For(With(carols), [], Inside, Today.AddDays(1), CampaignOffer.DismissedOn(saved, Today.AddDays(1))));
    }

    [Fact]
    public void OnlyTheRegionsOfCarriedOngoingCampaignsAreKeptOnThePhone()
    {
        Campaign carols = Carols();
        carols.Regions = ["r1", "r2"];
        Campaign easter = Carols();
        easter.Id = "easter";
        easter.Regions = ["r3"];
        OutreachNow now = With(carols, easter) with { Regions = [Region("r1"), Region("r2"), Region("r3")] };

        Assert.Equal(["r1", "r2"], CampaignMaps.ToKeep(now, [carols.Id], Today).Select(region => region.Id));
        Assert.Empty(CampaignMaps.ToKeep(now, [carols.Id], new DateOnly(2027, 1, 5)));
    }

    private static OutreachNow With(params Campaign[] campaigns) => OutreachNow.Empty with { Campaigns = campaigns };

    private static OutreachRegion Region(string id) => new() { Id = id, Name = id };

    private static Campaign Carols() => new()
    {
        Id = "carols",
        Name = "Carols",
        StartsOn = "2026-11-15",
        EndsOn = "2026-12-24",
        Stage = CampaignStage.Ongoing,
        StageSetOn = "2026-11-15",
        Area =
        [
            new GeoPoint { Lat = -27.35, Lng = 152.96 },
            new GeoPoint { Lat = -27.35, Lng = 152.97 },
            new GeoPoint { Lat = -27.34, Lng = 152.97 },
            new GeoPoint { Lat = -27.34, Lng = 152.96 },
        ],
    };
}

using GSBC.ChurchApp.Features.Outreach.Contracts;

namespace GSBC.ChurchApp.Features.Outreach.Client.Phone;

public static class CampaignOfferWords
{
    public static string Title(Campaign campaign) => $"You're in the {campaign.Name} area";

    public static string Ask(Campaign campaign) =>
        campaign.HandedOut.Trim() is { Length: > 0 } handedOut ? $"Carry {handedOut} too?" : $"Carry {campaign.Name} too?";
}

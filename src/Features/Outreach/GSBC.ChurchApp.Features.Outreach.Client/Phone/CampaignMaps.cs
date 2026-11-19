using GSBC.ChurchApp.Features.Outreach.Contracts;
using GSBC.ChurchApp.Features.Outreach.Maps.Contracts;
using GSBC.ChurchApp.Platform.Common;

namespace GSBC.ChurchApp.Features.Outreach.Client.Phone;

public sealed class CampaignMaps(RegionMaps regions, WalkChoices choices, TimeProvider time)
{
    public static IReadOnlyList<OutreachRegion> ToKeep(OutreachNow now, IReadOnlyList<string> carried, DateOnly today)
    {
        HashSet<string> wanted =
        [
            .. carried.Select(now.CampaignOf).OfType<Campaign>()
                .Where(campaign => !campaign.General && OutreachRules.IsActive(campaign, today))
                .SelectMany(campaign => campaign.Regions),
        ];
        return [.. now.Regions.Where(region => wanted.Contains(region.Id))];
    }

    public async Task KeepAsync(OutreachNow now)
    {
        if (!regions.KeepsFiles)
            return;
        DateOnly today = ChurchTime.Today(time);
        IReadOnlyList<string> carried = WalkPlanning.Carried(now, await choices.CarryingAsync(), today);
        foreach (OutreachRegion region in ToKeep(now, carried, today))
            if (!(await regions.OnPhoneAsync(region)).Kept)
                await regions.KeepAsync(region, false);
    }
}

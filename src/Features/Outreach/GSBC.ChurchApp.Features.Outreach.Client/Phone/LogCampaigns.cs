using GSBC.ChurchApp.Features.Outreach.Contracts;
using GSBC.ChurchApp.Platform.Common;

namespace GSBC.ChurchApp.Features.Outreach.Client.Phone;

public sealed class LogCampaigns(OutreachStore store, WalkChoices choices, TimeProvider time)
{
    public static readonly IReadOnlyList<string> Feeds = [OutreachFeeds.Campaigns];

    public async Task<IReadOnlyList<Campaign>> LoadAsync()
    {
        OutreachNow now = await store.LoadAsync();
        DateOnly today = ChurchTime.Today(time);
        IReadOnlyList<string> carried = WalkPlanning.Carried(now, await choices.CarryingAsync(), today);
        return [.. now.Campaigns.Where(campaign => OutreachRules.IsActive(campaign, today) || carried.Contains(campaign.Id))
            .OrderBy(campaign => carried.Contains(campaign.Id) ? carried.ToList().IndexOf(campaign.Id) : carried.Count)
            .ThenByDescending(campaign => !campaign.General)
            .ThenBy(campaign => campaign.Name)];
    }
}

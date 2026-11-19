using GSBC.ChurchApp.Features.Outreach.Contracts;
using GSBC.ChurchApp.Platform.Client.Preferences;
using GSBC.ChurchApp.Platform.Client.Signals;
using GSBC.ChurchApp.Platform.Common;

namespace GSBC.ChurchApp.Features.Outreach.Client.Phone;

public static class CampaignOffer
{
    public static Campaign? For(OutreachNow now, IReadOnlyList<string> carried, GeoPoint here, DateOnly today, IReadOnlySet<string> dismissed) =>
        now.Campaigns
            .Where(campaign => !campaign.General && OutreachRules.IsActive(campaign, today) && OutreachRules.IsAPolygon(campaign.Area))
            .Where(campaign => !carried.Contains(campaign.Id) && !dismissed.Contains(campaign.Id))
            .Where(campaign => OutreachRules.Contains(campaign.Area, here))
            .OrderBy(campaign => OutreachRules.DateOf(campaign.EndsOn) ?? DateOnly.MaxValue)
            .ThenBy(campaign => campaign.Name, StringComparer.CurrentCultureIgnoreCase)
            .FirstOrDefault();

    public static IReadOnlySet<string> DismissedOn(string? saved, DateOnly today)
    {
        if (saved?.Split(':', 2) is not [{ } day, { } ids] || OutreachRules.DateOf(day) != today)
            return new HashSet<string>();
        return ids.Split(',', StringSplitOptions.RemoveEmptyEntries).ToHashSet();
    }

    public static string Dismiss(string? saved, DateOnly today, string campaign) =>
        $"{OutreachRules.Format(today)}:{string.Join(',', DismissedOn(saved, today).Append(campaign).Distinct())}";
}

public sealed class CampaignOffers(OutreachStore store, WhereYouAre where, WalkChoices choices, CampaignMaps maps, ILocalPreferences preferences, ClientSignals signals, TimeProvider time)
{
    public static readonly IReadOnlyList<string> Feeds = [OutreachFeeds.Campaigns];

    private const string DismissedKey = "outreach.offer.dismissed";

    public async Task<IReadOnlyList<Campaign>> LoadAsync()
    {
        if (await where.FindAsync(mayAsk: false) is not { Point: { } here })
            return [];
        OutreachNow now = await store.LoadAsync();
        DateOnly today = ChurchTime.Today(time);
        IReadOnlyList<string> carried = WalkPlanning.Carried(now, await choices.CarryingAsync(), today);
        return CampaignOffer.For(now, carried, EngineInputs.Point(here), today, CampaignOffer.DismissedOn(await preferences.GetAsync(DismissedKey), today)) is { } offered ? [offered] : [];
    }

    public async Task CarryAsync(Campaign campaign)
    {
        OutreachNow now = await store.LoadAsync();
        DateOnly today = ChurchTime.Today(time);
        IReadOnlyList<string> carried = WalkPlanning.Carried(now, await choices.CarryingAsync(), today);
        await choices.CarryAsync(carried.Append(campaign.Id).Distinct());
        signals.ChangedHere(OutreachGoals.Feeds);
        await maps.KeepAsync(now);
    }

    public async Task DismissAsync(Campaign campaign) =>
        await preferences.SetAsync(DismissedKey, CampaignOffer.Dismiss(await preferences.GetAsync(DismissedKey), ChurchTime.Today(time), campaign.Id));
}

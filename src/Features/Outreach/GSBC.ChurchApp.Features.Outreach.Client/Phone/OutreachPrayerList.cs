using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using GSBC.ChurchApp.Features.Outreach.Contracts;
using GSBC.ChurchApp.Platform.Client.Access;
using GSBC.ChurchApp.Platform.Client.Feeds;
using GSBC.ChurchApp.Platform.Client.Outbox;
using GSBC.ChurchApp.Platform.Client.Preferences;

namespace GSBC.ChurchApp.Features.Outreach.Client.Phone;

public sealed record PrayerLine(
    string Id,
    DateTime At,
    string Campaign,
    IReadOnlyList<WhatHappened> Happened,
    string FirstName,
    string Point,
    string WrittenBy,
    bool Yours,
    bool Answered,
    string Answer,
    bool WaitingToSend);

public sealed record PrayerListView(bool MaySee, IReadOnlyList<PrayerLine> Lines, IReadOnlyList<Campaign> Campaigns)
{
    public static PrayerListView Hidden { get; } = new(false, [], []);

    public string CampaignName(string id) => Campaigns.FirstOrDefault(campaign => campaign.Id == id)?.Name ?? OutreachCampaigns.GeneralName;
}

public sealed class PendingPrayerMark
{
    public string Id { get; set; } = "";
    public bool Retired { get; set; }
    public bool Answered { get; set; }
    public string Answer { get; set; } = "";
    public DateTime At { get; set; }
}

public static class PrayerListing
{
    private static readonly TimeSpan LongestPending = TimeSpan.FromDays(OutreachRules.LogDaysBack + 1);

    public static IReadOnlyList<PrayerLine> Of(IEnumerable<PrayerPoint> points, IReadOnlySet<string> mine, IReadOnlyList<PendingPrayerMark> pending)
    {
        Dictionary<string, PendingPrayerMark> marks = pending.GroupBy(mark => mark.Id).ToDictionary(group => group.Key, group => group.MaxBy(mark => mark.At)!);
        return points.DistinctBy(point => point.Id)
            .Where(point => point.RetiredAt is null && marks.GetValueOrDefault(point.Id) is not { Retired: true })
            .OrderByDescending(point => point.At)
            .Select(point => Line(point, mine.Contains(point.Id), marks.GetValueOrDefault(point.Id)))
            .ToList();
    }

    public static List<PendingPrayerMark> Unsettled(IEnumerable<PrayerPoint> points, IReadOnlyList<PendingPrayerMark> pending, DateTime now)
    {
        Dictionary<string, PrayerPoint> shown = points.DistinctBy(point => point.Id).ToDictionary(point => point.Id);
        return [.. pending.Where(mark => mark.At > now - LongestPending && !Settled(mark, shown.GetValueOrDefault(mark.Id)))];
    }

    private static bool Settled(PendingPrayerMark mark, PrayerPoint? point) =>
        mark.Retired ? point is null || point.RetiredAt is not null
        : point is not null && (point.AnsweredAt is not null) == mark.Answered && (!mark.Answered || point.Answer == mark.Answer);

    private static PrayerLine Line(PrayerPoint point, bool yours, PendingPrayerMark? mark) => new(
        point.Id, point.At, point.Campaign, point.Happened, point.FirstName, point.Point, point.WrittenBy, yours,
        mark?.Answered ?? point.AnsweredAt is not null,
        mark is null ? point.Answer : mark.Answered ? mark.Answer : "",
        mark is not null);
}

public sealed class OutreachPrayerList(ILocalFeeds feeds, IAccess access, IOutbox outbox, ILocalPreferences preferences, TimeProvider time)
{
    public static readonly IReadOnlyList<string> Feeds = [OutreachFeeds.Prayer, OutreachFeeds.Mine, OutreachFeeds.Campaigns];

    private const string PendingKey = "outreach.prayer.marks";
    private const string ConversationPrefix = "conversation/";
    private const int Page = 500;

    public bool MaySee => access.CanSomewhere(OutreachPermissions.PrayerView);

    public async Task<PrayerListView> LoadAsync()
    {
        if (!MaySee || !feeds.IsAvailable)
            return PrayerListView.Hidden;
        List<PrayerPoint> points = await ReadAllAsync<PrayerPoint>(OutreachFeeds.Prayer);
        HashSet<string> mine = [.. (await ReadRecordsAsync(OutreachFeeds.Mine))
            .Where(record => record.Id.StartsWith(ConversationPrefix, StringComparison.Ordinal))
            .Select(record => record.Id[ConversationPrefix.Length..])];
        List<PendingPrayerMark> pending = PrayerListing.Unsettled(points, await PendingAsync(), time.GetUtcNow().UtcDateTime);
        await KeepAsync(pending);
        return new PrayerListView(true, PrayerListing.Of(points, mine, pending), await ReadAllAsync<Campaign>(OutreachFeeds.Campaigns));
    }

    public Task MarkAnsweredAsync(string id, string answer) =>
        SendAsync(new PrayerPointMark { Id = id, Answered = true, Answer = OutreachRules.Clip(answer, OutreachRules.LongestAnswer) });

    public Task MarkNotAnsweredAsync(string id) => SendAsync(new PrayerPointMark { Id = id });

    public Task RetireAsync(PrayerLine line) =>
        SendAsync(new PrayerPointMark { Id = line.Id, Retired = true, Answered = line.Answered, Answer = line.Answer });

    private async Task SendAsync(PrayerPointMark mark)
    {
        List<PendingPrayerMark> pending = await PendingAsync();
        pending.RemoveAll(found => found.Id == mark.Id);
        pending.Add(new PendingPrayerMark { Id = mark.Id, Retired = mark.Retired, Answered = mark.Answered, Answer = mark.Answer, At = time.GetUtcNow().UtcDateTime });
        await KeepAsync(pending);
        await outbox.EnqueueAsync(OutreachMethods.Under + "MarkPrayerPoint", mark, OutreachContractsModel.Instance);
    }

    private async Task<List<PendingPrayerMark>> PendingAsync() =>
        JsonSerializer.Deserialize(await preferences.GetAsync(PendingKey) ?? "[]", OutreachPhoneJson.Default.ListPendingPrayerMark) ?? [];

    private async Task KeepAsync(List<PendingPrayerMark> pending) =>
        await preferences.SetAsync(PendingKey, JsonSerializer.Serialize(pending, OutreachPhoneJson.Default.ListPendingPrayerMark));

    private async Task<List<T>> ReadAllAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] T>(string feed)
    {
        List<T> all = [];
        foreach (StoredRecord record in await ReadRecordsAsync(feed))
        {
            using MemoryStream stream = new(record.Payload);
            all.Add(OutreachContractsModel.Instance.Deserialize<T>(stream));
        }
        return all;
    }

    private async Task<List<StoredRecord>> ReadRecordsAsync(string feed)
    {
        List<StoredRecord> all = [];
        for (int offset = 0; ; offset += Page)
        {
            IReadOnlyList<StoredRecord> page = await feeds.ReadPageAsync(new FeedPageQuery(feed, Limit: Page, Offset: offset));
            all.AddRange(page);
            if (page.Count < Page)
                return all;
        }
    }
}

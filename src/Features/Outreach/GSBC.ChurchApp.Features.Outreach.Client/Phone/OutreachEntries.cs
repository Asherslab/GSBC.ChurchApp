using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using GSBC.ChurchApp.Features.Outreach.Contracts;
using GSBC.ChurchApp.Platform.Client.Access;
using GSBC.ChurchApp.Platform.Client.Feeds;
using GSBC.ChurchApp.Platform.Client.Outbox;
using GSBC.ChurchApp.Platform.Client.Preferences;
using GSBC.ChurchApp.Platform.Common;

namespace GSBC.ChurchApp.Features.Outreach.Client.Phone;

public sealed record ConversationDraft(
    IReadOnlyList<WhatHappened> Happened,
    string FirstName = "",
    string PrayerPoint = "",
    bool FollowUpWanted = false,
    bool Consent = false,
    string Contact = "")
{
    public static ConversationDraft Nothing { get; } = new([]);

    public static ConversationDraft Of(Conversation conversation) =>
        new([.. conversation.Happened], conversation.FirstName, conversation.PrayerPoint, conversation.FollowUpWanted, conversation.Consent);

    public bool IsEmpty => Happened.Count == 0 && FirstName.Trim().Length == 0 && PrayerPoint.Trim().Length == 0 && !FollowUpWanted;

    public string? WhyNot =>
        FollowUpWanted && Consent && Contact.Trim().Length == 0 && FirstName.Trim().Length == 0 ? "Add their first name and their phone or email."
        : FollowUpWanted && Consent && Contact.Trim().Length == 0 ? "Add their phone or email."
        : FollowUpWanted && Consent && FirstName.Trim().Length == 0 ? "Add their first name."
        : null;
}

public sealed record LogDraft(string Campaign, DateOnly On, int Tracts)
{
    public string? WhyNot(DateOnly today, DateOnly? kept = null) =>
        On != kept && (On > today || On < today.AddDays(-OutreachRules.LogDaysBack)) ? $"Choose a day from the last {OutreachRules.LogDaysBack} days."
        : Tracts is < 0 or > OutreachRules.MostTractsAtOnce ? $"Say how many were handed out, up to {OutreachRules.MostTractsAtOnce:N0}."
        : null;
}

public sealed record MyEntries(IReadOnlyList<Conversation> Conversations, IReadOnlyList<LoggedOutreach> Logs)
{
    public static MyEntries None { get; } = new([], []);

    public IEnumerable<Conversation> Of(LoggedOutreach log) => Conversations.Where(conversation => conversation.LogId == log.Id);

    public IEnumerable<Conversation> Of(string walkId) => Conversations.Where(conversation => conversation.WalkId == walkId);
}

public sealed class KeptEntry
{
    public string Kind { get; set; } = "";
    public string Id { get; set; } = "";
    public string Payload { get; set; } = "";
    public long EditedAt { get; set; }
}

[JsonSerializable(typeof(List<KeptEntry>))]
[JsonSerializable(typeof(List<string>))]
internal sealed partial class EntriesJson : JsonSerializerContext;

public sealed class OutreachEntries(IOutbox outbox, ILocalPreferences preferences, ILocalFeeds feeds, IAccess access, TimeProvider time)
{
    public static readonly IReadOnlyList<string> Feeds = [OutreachFeeds.Mine];

    private const string Service = "/gsbc.outreach.Outreach/";
    private const string KeptKey = "outreach.mine.kept";
    private const string ForgottenKey = "outreach.mine.forgotten";
    private const string ConversationKind = "conversation";
    private const string LogKind = "log";
    private const int Kept = 400;
    private const int Page = 500;

    public event Action? Changed;

    public DateOnly Today => ChurchTime.Today(time);

    public async Task<string> RecordAsync(ConversationDraft draft, string campaign, string walkId = "", string logId = "", AddressPoint? address = null,
        DateTime? at = null, string? id = null)
    {
        Conversation conversation = new()
        {
            Id = id ?? Guid.NewGuid().ToString(),
            At = at ?? time.GetUtcNow().UtcDateTime,
            Campaign = campaign,
            WalkId = walkId,
            LogId = logId,
            Address = address,
            Happened = [.. draft.Happened.Distinct().Order()],
            FirstName = OutreachRules.Clip(draft.FirstName.Trim(), OutreachRules.LongestFirstName),
            PrayerPoint = OutreachRules.Clip(draft.PrayerPoint.Trim(), OutreachRules.LongestPrayerPoint),
            FollowUpWanted = draft.FollowUpWanted,
            Consent = draft.FollowUpWanted && draft.Consent,
            Contact = draft.FollowUpWanted && draft.Consent ? OutreachRules.Clip(draft.Contact.Trim(), OutreachRules.LongestContact) : "",
        };
        await outbox.EnqueueAsync(Service + "RecordConversation", conversation, OutreachContractsModel.Instance);
        conversation.Contact = "";
        await KeepAsync(ConversationKind, conversation.Id, conversation);
        return conversation.Id;
    }

    public async Task ChangeAsync(Conversation kept, ConversationDraft draft) =>
        await RecordAsync(draft, kept.Campaign, kept.WalkId, kept.LogId, kept.Address, kept.At, kept.Id);

    public async Task ForgetConversationAsync(string id)
    {
        await outbox.EnqueueAsync(Service + "ForgetConversation", new MarkRef { Id = id }, OutreachContractsModel.Instance);
        await ForgetAsync([id]);
    }

    public async Task<string> LogAsync(LogDraft draft, IReadOnlyList<ConversationDraft> conversations, string? id = null)
    {
        LoggedOutreach log = new()
        {
            Id = id ?? Guid.NewGuid().ToString(),
            Campaign = draft.Campaign,
            On = OutreachRules.Format(draft.On),
            Tracts = Math.Clamp(draft.Tracts, 0, OutreachRules.MostTractsAtOnce),
            At = time.GetUtcNow().UtcDateTime,
        };
        await outbox.EnqueueAsync(Service + "LogOutreach", log, OutreachContractsModel.Instance);
        await KeepAsync(LogKind, log.Id, log);
        DateTime said = SaidOn(draft.On);
        foreach (ConversationDraft conversation in conversations)
            await RecordAsync(conversation, draft.Campaign, logId: log.Id, at: said);
        return log.Id;
    }

    public async Task ChangeLogAsync(LoggedOutreach kept, LogDraft draft) => await LogAsync(draft, [], kept.Id);

    public async Task ForgetLogAsync(string id)
    {
        MyEntries mine = await LoadAsync();
        await outbox.EnqueueAsync(Service + "ForgetLog", new MarkRef { Id = id }, OutreachContractsModel.Instance);
        await ForgetAsync([id, .. mine.Conversations.Where(conversation => conversation.LogId == id).Select(conversation => conversation.Id)]);
    }

    public async Task<MyEntries> LoadAsync()
    {
        HashSet<string> forgotten = [.. await ReadAsync(ForgottenKey, EntriesJson.Default.ListString)];
        Dictionary<string, (long Version, Conversation Value)> conversations = [];
        Dictionary<string, (long Version, LoggedOutreach Value)> logs = [];
        if (feeds.IsAvailable && access.SignedIn)
            foreach (StoredRecord record in await ReadMineAsync())
            {
                if (record.Id.StartsWith(ConversationKind + "/", StringComparison.Ordinal))
                    conversations[record.Id[(ConversationKind.Length + 1)..]] = (record.Version, Decode<Conversation>(record.Payload));
                else if (record.Id.StartsWith(LogKind + "/", StringComparison.Ordinal))
                    logs[record.Id[(LogKind.Length + 1)..]] = (record.Version, Decode<LoggedOutreach>(record.Payload));
            }
        foreach (KeptEntry entry in await ReadAsync(KeptKey, EntriesJson.Default.ListKeptEntry))
        {
            byte[] payload = Convert.FromBase64String(entry.Payload);
            if (entry.Kind == ConversationKind && (!conversations.TryGetValue(entry.Id, out var synced) || synced.Version < entry.EditedAt))
                conversations[entry.Id] = (entry.EditedAt, Decode<Conversation>(payload));
            else if (entry.Kind == LogKind && (!logs.TryGetValue(entry.Id, out var syncedLog) || syncedLog.Version < entry.EditedAt))
                logs[entry.Id] = (entry.EditedAt, Decode<LoggedOutreach>(payload));
        }
        return new MyEntries(
            [.. conversations.Where(pair => !forgotten.Contains(pair.Key)).Select(pair => pair.Value.Value).OrderByDescending(conversation => conversation.At)],
            [.. logs.Where(pair => !forgotten.Contains(pair.Key)).Select(pair => pair.Value.Value).OrderByDescending(log => log.On).ThenByDescending(log => log.At)]);
    }

    private static DateTime SaidOn(DateOnly day) => ChurchTime.ToUtc(day.ToDateTime(new TimeOnly(12, 0)));

    private async Task KeepAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] T>(string kind, string id, T value)
    {
        List<KeptEntry> kept = [.. (await ReadAsync(KeptKey, EntriesJson.Default.ListKeptEntry)).Where(entry => entry.Id != id)];
        using MemoryStream stream = new();
        OutreachContractsModel.Instance.Serialize(stream, value);
        kept.Insert(0, new KeptEntry { Kind = kind, Id = id, Payload = Convert.ToBase64String(stream.ToArray()), EditedAt = time.GetUtcNow().UtcTicks });
        await preferences.SetAsync(KeptKey, JsonSerializer.Serialize(kept.Take(Kept).ToList(), EntriesJson.Default.ListKeptEntry));
        Changed?.Invoke();
    }

    private async Task ForgetAsync(IReadOnlyList<string> ids)
    {
        List<KeptEntry> kept = [.. (await ReadAsync(KeptKey, EntriesJson.Default.ListKeptEntry)).Where(entry => !ids.Contains(entry.Id))];
        await preferences.SetAsync(KeptKey, JsonSerializer.Serialize(kept, EntriesJson.Default.ListKeptEntry));
        List<string> forgotten = [.. ids, .. (await ReadAsync(ForgottenKey, EntriesJson.Default.ListString)).Except(ids)];
        await preferences.SetAsync(ForgottenKey, JsonSerializer.Serialize(forgotten.Take(Kept).ToList(), EntriesJson.Default.ListString));
        Changed?.Invoke();
    }

    private async Task<List<T>> ReadAsync<T>(string key, JsonTypeInfo<List<T>> type)
    {
        string? json = await preferences.GetAsync(key);
        if (string.IsNullOrEmpty(json))
            return [];
        try
        {
            return JsonSerializer.Deserialize(json, type) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    private async Task<List<StoredRecord>> ReadMineAsync()
    {
        List<StoredRecord> all = [];
        for (int offset = 0; ; offset += Page)
        {
            IReadOnlyList<StoredRecord> page = await feeds.ReadPageAsync(new FeedPageQuery(OutreachFeeds.Mine, Limit: Page, Offset: offset));
            all.AddRange(page);
            if (page.Count < Page)
                return all;
        }
    }

    private static T Decode<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] T>(byte[] payload)
    {
        using MemoryStream stream = new(payload);
        return OutreachContractsModel.Instance.Deserialize<T>(stream);
    }
}

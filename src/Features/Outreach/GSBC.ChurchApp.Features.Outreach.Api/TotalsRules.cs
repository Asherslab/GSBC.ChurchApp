using System.Globalization;
using GSBC.ChurchApp.Features.Outreach.Api.Data;
using GSBC.ChurchApp.Features.Outreach.Contracts;
using GSBC.ChurchApp.Platform.Common;

namespace GSBC.ChurchApp.Features.Outreach.Api;

internal sealed record OutreachDone(IReadOnlyList<WalkRecord> Walks, IReadOnlyList<LogRecord> Logs, IReadOnlyList<ConversationRecord> Conversations)
{
    public IEnumerable<Guid?> People => Walks.Select(walk => walk.UserId).Concat(Logs.Select(log => log.UserId)).Concat(Conversations.Select(talk => talk.UserId));
}

internal static class TotalsRules
{
    private static readonly CultureInfo Australian = CultureInfo.GetCultureInfo("en-AU");

    public static List<TotalsRow> Rows(OutreachDone done, TotalsBy by) =>
        Grouped(done, walk => [StartOf(ChurchTime.DayOf(walk.StartedAt), by)], log => StartOf(log.On, by), talk => StartOf(ChurchTime.DayOf(talk.At), by))
            .Select(group => Totalled(new TotalsRow
            {
                Label = group.Key.ToString("d MMM yyyy", Australian),
                Starts = ChurchTime.ToUtc(group.Key.ToDateTime(TimeOnly.MinValue)),
            }, group.Value))
            .OrderBy(row => row.Starts)
            .ToList();

    public static List<TotalsRow> ByCampaign(OutreachDone done, IReadOnlyDictionary<Guid, string> campaignNames) =>
        Grouped(done, walk => walk.Campaigns, log => log.CampaignId, talk => talk.CampaignId)
            .Select(group => Totalled(new TotalsRow
            {
                Label = campaignNames.GetValueOrDefault(group.Key, "A campaign since deleted"),
                Starts = group.Value.Earliest,
            }, group.Value))
            .OrderByDescending(row => row.Letterboxes)
            .ToList();

    public static List<TotalsRow> ByOutreachDay(IReadOnlyList<WalkRecord> walks, IReadOnlyDictionary<Guid, DayRecord> days, IReadOnlyDictionary<Guid, string> campaignNames) =>
        walks.Where(walk => walk.DayId is { } day && days.ContainsKey(day))
            .GroupBy(walk => days[walk.DayId!.Value])
            .Select(group => Totalled(new TotalsRow
            {
                Label = $"{ChurchTime.DayOf(group.Key.StartsAt).ToString("ddd d MMM yyyy", Australian)} · {campaignNames.GetValueOrDefault(group.Key.CampaignId, "A campaign since deleted")}",
                Starts = group.Key.StartsAt,
            }, new OutreachDone(group.ToList(), [], [])))
            .OrderByDescending(row => row.Starts)
            .ToList();

    public static (List<WalkerTotal> Named, WalkerTotal Anonymous) Walkers(OutreachDone done, IReadOnlyDictionary<Guid, string> names)
    {
        List<WalkerTotal> named = done.People.OfType<Guid>().Distinct().Where(names.ContainsKey)
            .Select(user => Total(PersonNames.Short(names[user]), Of(done, user)))
            .OrderByDescending(total => total.Letterboxes).ThenByDescending(total => total.Metres).ThenBy(total => total.Name, StringComparer.Ordinal)
            .ToList();
        WalkerTotal anonymous = Total("", new OutreachDone(
            [.. done.Walks.Where(walk => !Named(walk.UserId, names))], [.. done.Logs.Where(log => !Named(log.UserId, names))],
            [.. done.Conversations.Where(talk => !Named(talk.UserId, names))]));
        return (named, anonymous);
    }

    public static int Tracts(OutreachDone done) =>
        done.Walks.Sum(walk => walk.Letterboxes + walk.Tracts) + done.Logs.Sum(log => log.Tracts);

    public static int Conversations(OutreachDone done) => done.Walks.Sum(walk => walk.Conversations) + done.Conversations.Count;

    private static bool Named(Guid? user, IReadOnlyDictionary<Guid, string> names) => user is { } id && names.ContainsKey(id);

    private static OutreachDone Of(OutreachDone done, Guid user) =>
        new([.. done.Walks.Where(walk => walk.UserId == user)], [.. done.Logs.Where(log => log.UserId == user)], [.. done.Conversations.Where(talk => talk.UserId == user)]);

    private sealed class Bucket
    {
        public List<WalkRecord> Walks { get; } = [];
        public List<LogRecord> Logs { get; } = [];
        public List<ConversationRecord> Talks { get; } = [];
        public DateTime Earliest { get; set; } = DateTime.MaxValue;

        public static implicit operator OutreachDone(Bucket bucket) => new(bucket.Walks, bucket.Logs, bucket.Talks);
    }

    private static Dictionary<TKey, Bucket> Grouped<TKey>(OutreachDone done, Func<WalkRecord, IEnumerable<TKey>> walkKeys, Func<LogRecord, TKey> logKey,
        Func<ConversationRecord, TKey> talkKey) where TKey : notnull
    {
        Dictionary<TKey, Bucket> buckets = [];
        Bucket Into(TKey key, DateTime at)
        {
            if (!buckets.TryGetValue(key, out Bucket? bucket))
                buckets[key] = bucket = new Bucket();
            bucket.Earliest = at < bucket.Earliest ? at : bucket.Earliest;
            return bucket;
        }
        foreach (WalkRecord walk in done.Walks)
            foreach (TKey key in walkKeys(walk))
                Into(key, walk.StartedAt).Walks.Add(walk);
        foreach (LogRecord log in done.Logs)
            Into(logKey(log), log.At).Logs.Add(log);
        foreach (ConversationRecord talk in done.Conversations)
            Into(talkKey(talk), talk.At).Talks.Add(talk);
        return buckets;
    }

    private static DateOnly StartOf(DateOnly day, TotalsBy by) => by switch
    {
        TotalsBy.Month => new DateOnly(day.Year, day.Month, 1),
        TotalsBy.Week => ChurchTime.WeekStart(day),
        _ => day,
    };

    private static TotalsRow Totalled(TotalsRow row, OutreachDone done)
    {
        row.Walks = done.Walks.Count;
        row.Metres = done.Walks.Sum(walk => walk.Metres);
        row.Letterboxes = done.Walks.Sum(walk => walk.Letterboxes);
        row.Doors = done.Walks.Sum(walk => walk.Doors);
        row.Conversations = Conversations(done);
        row.Tracts = Tracts(done);
        row.TractsLogged = done.Logs.Sum(log => log.Tracts);
        row.Walkers = done.Walks.Select(walk => walk.UserId?.ToString() ?? walk.InstallId?.ToString() ?? walk.Id.ToString())
            .Concat(done.Logs.Select(log => log.UserId?.ToString() ?? log.InstallId?.ToString() ?? log.Id.ToString())).Distinct().Count();
        return row;
    }

    private static WalkerTotal Total(string name, OutreachDone done) => new()
    {
        Name = name, Walks = done.Walks.Count, Metres = done.Walks.Sum(walk => walk.Metres), Letterboxes = done.Walks.Sum(walk => walk.Letterboxes),
        Doors = done.Walks.Sum(walk => walk.Doors), Tracts = Tracts(done), Conversations = Conversations(done),
    };
}

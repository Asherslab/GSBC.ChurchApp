using GSBC.ChurchApp.Features.Outreach.Api.Data;
using GSBC.ChurchApp.Platform.Api.People;
using GSBC.ChurchApp.Platform.Common;
using Microsoft.EntityFrameworkCore;

namespace GSBC.ChurchApp.Features.Outreach.Api;

internal sealed class OutreachNames(OutreachDbContext db, IPeopleIndex people)
{
    public async Task<IReadOnlyDictionary<Guid, string>> OfAsync(IEnumerable<Guid?> users, CancellationToken cancellationToken)
    {
        HashSet<Guid> known = users.OfType<Guid>().ToHashSet();
        return known.Count == 0 ? new Dictionary<Guid, string>() : await people.NamesAsync(known, cancellationToken);
    }

    public async Task<string> ShortAsync(Guid? user, CancellationToken cancellationToken) =>
        Short(user, await OfAsync([user], cancellationToken));

    public static string Short(Guid? user, IReadOnlyDictionary<Guid, string> names) =>
        user is { } id && names.TryGetValue(id, out string? name) ? PersonNames.Short(name) : "";

    public async Task KeepAsync(DateTime now, CancellationToken cancellationToken)
    {
        HashSet<Guid> users =
        [
            .. await db.Walks.Where(walk => walk.UserId != null).Select(walk => walk.UserId!.Value).Distinct().ToListAsync(cancellationToken),
            .. await db.Conversations.Where(conversation => conversation.UserId != null).Select(conversation => conversation.UserId!.Value).Distinct()
                .ToListAsync(cancellationToken),
            .. await db.Logs.Where(log => log.UserId != null).Select(log => log.UserId!.Value).Distinct().ToListAsync(cancellationToken),
        ];
        IReadOnlyDictionary<Guid, string> names = users.Count == 0 ? new Dictionary<Guid, string>() : await people.NamesAsync(users, cancellationToken);
        Dictionary<Guid, PersonNameRecord> kept = await db.Names.ToDictionaryAsync(name => name.UserId, cancellationToken);
        foreach (PersonNameRecord gone in kept.Values.Where(name => !names.ContainsKey(name.UserId)))
            db.Names.Remove(gone);
        foreach ((Guid user, string name) in names)
        {
            if (!kept.TryGetValue(user, out PersonNameRecord? record))
                db.Names.Add(new PersonNameRecord { UserId = user, Name = name, ChangedAt = now });
            else if (record.Name != name)
                (record.Name, record.ChangedAt) = (name, now);
        }
    }
}

using Grpc.Core;
using GSBC.ChurchApp.Features.Outreach.Api.Data;
using GSBC.ChurchApp.Features.Outreach.Contracts;
using GSBC.ChurchApp.Platform.Common;
using Microsoft.EntityFrameworkCore;

namespace GSBC.ChurchApp.Features.Outreach.Api;

internal sealed class OutreachLogs(OutreachDbContext db, OutreachPublisher publisher, OutreachConversations conversations, TimeProvider time)
{
    public async Task RecordAsync(Guid install, Guid? user, LoggedOutreach asked, CancellationToken cancellationToken)
    {
        Guid id = Guid.TryParse(asked.Id, out Guid given) && given != Guid.Empty ? given : throw Invalid("Logged outreach needs its id.");
        DateTime now = Now;
        LogRecord? log = await db.Logs.FirstOrDefaultAsync(found => found.Id == id, cancellationToken);
        if (LogRules.WhyNot(asked, ChurchTime.DayOf(now), log?.On) is { } why)
            throw Invalid(why);
        if (log is not null && log.InstallId != install && (user is null || log.UserId != user))
            throw new RpcException(new Status(StatusCode.PermissionDenied, "That was logged by someone else."));
        if (log is null)
        {
            int today = await db.Logs.CountAsync(found => found.InstallId == install && found.At > now - OutreachLimits.Day, cancellationToken);
            OutreachLimits.Check(today, OutreachLimits.LogsPerDay, "logs of outreach");
            log = new LogRecord { Id = id, InstallId = install, UserId = user, At = now };
            db.Logs.Add(log);
        }
        log.CampaignId = Guid.TryParse(asked.Campaign, out Guid chosen) && await db.Campaigns.AnyAsync(found => found.Id == chosen, cancellationToken)
            ? chosen
            : OutreachCampaigns.GeneralId;
        log.On = OutreachRules.DateOf(asked.On)!.Value;
        log.Tracts = asked.Tracts;
        log.ChangedAt = now;
        publisher.Log(log, now);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task ForgetAsync(Guid install, Guid? user, MarkRef mark, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(mark.Id, out Guid id) || await db.Logs.FirstOrDefaultAsync(found => found.Id == id, cancellationToken) is not { } log
            || (log.InstallId != install && (user is null || log.UserId != user)))
            return;
        foreach (ConversationRecord conversation in await db.Conversations.Where(conversation => conversation.LogId == id).ToListAsync(cancellationToken))
            await conversations.RemoveAsync(conversation, cancellationToken);
        db.Logs.Remove(log);
        publisher.LogGone(id, log.UserId, Now);
        await db.SaveChangesAsync(cancellationToken);
    }

    private DateTime Now => time.GetUtcNow().UtcDateTime;

    private static RpcException Invalid(string message) => new(new Status(StatusCode.InvalidArgument, message));
}

internal static class LogRules
{
    public static string? WhyNot(LoggedOutreach log, DateOnly today, DateOnly? kept) =>
        OutreachRules.DateOf(log.On) is not { } on || (on != kept && (on > today || on < today.AddDays(-OutreachRules.LogDaysBack)))
            ? $"Choose a day from the last {OutreachRules.LogDaysBack} days."
            : log.Tracts is < 0 or > OutreachRules.MostTractsAtOnce ? $"Say how many were handed out, up to {OutreachRules.MostTractsAtOnce:N0}."
            : null;
}

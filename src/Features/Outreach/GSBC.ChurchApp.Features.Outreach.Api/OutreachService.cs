using Grpc.Core;
using GSBC.ChurchApp.Features.Outreach.Contracts;
using GSBC.ChurchApp.Platform.Api.Access;
using GSBC.ChurchApp.Platform.Api.Installs;
using ProtoBuf.Grpc;

namespace GSBC.ChurchApp.Features.Outreach.Api;

internal sealed class OutreachService(Walking walking, OutreachConversations conversations, OutreachLogs logs) : IOutreachService
{
    public async ValueTask<Done> RecordWalkAsync(WalkPiece request, CallContext context = default)
    {
        await walking.RecordAsync(CallingInstall.Of(context), CallerId(context), request, context.CancellationToken);
        return new Done();
    }

    public async ValueTask<Done> NoJunkMailAsync(NoJunkMail request, CallContext context = default)
    {
        await walking.NoJunkMailAsync(CallingInstall.Of(context), CallerId(context), request, context.CancellationToken);
        return new Done();
    }

    public async ValueTask<Done> UndoNoJunkMailAsync(MarkRef request, CallContext context = default)
    {
        await walking.UndoNoJunkMailAsync(CallingInstall.Of(context), request, context.CancellationToken);
        return new Done();
    }

    public async ValueTask<Done> DoorAsync(DoorOutcome request, CallContext context = default)
    {
        await walking.DoorAsync(CallingInstall.Of(context), CallerId(context), request, context.CancellationToken);
        return new Done();
    }

    public async ValueTask<Done> ReportAsync(ReportSend request, CallContext context = default)
    {
        await walking.ReportAsync(CallingInstall.Of(context), CallerId(context), request, context.CancellationToken);
        return new Done();
    }

    public async ValueTask<Done> ClaimAsync(ClaimSend request, CallContext context = default)
    {
        await walking.ClaimAsync(CallingInstall.Of(context), CallerId(context), request, context.CancellationToken);
        return new Done();
    }

    public async ValueTask<Done> UnclaimAsync(MarkRef request, CallContext context = default)
    {
        await walking.UnclaimAsync(CallingInstall.Of(context), CallerId(context), request, context.CancellationToken);
        return new Done();
    }

    public ValueTask<Done> CountingAsync(CountingSave request, CallContext context = default) => ValueTask.FromResult(new Done());

    public async ValueTask<Done> RecordConversationAsync(Conversation request, CallContext context = default)
    {
        await conversations.RecordAsync(CallingInstall.Of(context), CallerId(context), request, context.CancellationToken);
        return new Done();
    }

    public async ValueTask<Done> ForgetConversationAsync(MarkRef request, CallContext context = default)
    {
        await conversations.ForgetAsync(CallingInstall.Of(context), CallerId(context), request, context.CancellationToken);
        return new Done();
    }

    public async ValueTask<Done> MarkPrayerPointAsync(PrayerPointMark request, CallContext context = default)
    {
        await conversations.MarkOwnAsync(CallingInstall.Of(context), CallerId(context), request, context.CancellationToken);
        return new Done();
    }

    public async ValueTask<Done> LogOutreachAsync(LoggedOutreach request, CallContext context = default)
    {
        await logs.RecordAsync(CallingInstall.Of(context), CallerId(context), request, context.CancellationToken);
        return new Done();
    }

    public async ValueTask<Done> ForgetLogAsync(MarkRef request, CallContext context = default)
    {
        await logs.ForgetAsync(CallingInstall.Of(context), CallerId(context), request, context.CancellationToken);
        return new Done();
    }

    private static Guid? CallerId(CallContext context) =>
        context.ServerCallContext?.GetHttpContext().User is { } user ? Caller.UserId(user) : null;
}

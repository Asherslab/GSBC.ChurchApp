using Grpc.Core;
using GSBC.ChurchApp.Features.Outreach.Contracts;
using GSBC.ChurchApp.Features.Outreach.Maps.Contracts;
using GSBC.ChurchApp.Platform.Api.Access;
using ProtoBuf.Grpc;

namespace GSBC.ChurchApp.Features.Outreach.Api;

internal sealed class OutreachAdminService(
    OutreachPlanning planning,
    OutreachReview review,
    OutreachConversations conversations,
    OutreachGoals goals,
    OutreachOldRecords oldRecords,
    IAddressSearch addresses) : IOutreachAdminService
{
    public async ValueTask<AddressMatches> FindAddressesAsync(AddressSearch request, CallContext context = default) => new()
    {
        Addresses = [.. (await addresses.FindAsync(request.Text, context.CancellationToken)).Select(found => new AddressMatch
        {
            AddressKey = found.AddressKey, Label = found.Label, Region = found.RegionId, Point = new GeoPoint { Lat = found.Latitude, Lng = found.Longitude },
        })],
    };

    public async ValueTask<RunningMinistries> MinistriesAsync(MinistryRef request, CallContext context = default) =>
        await planning.MinistriesAsync(context.CancellationToken);

    public async ValueTask<OutreachDesk> DeskAsync(MinistryRef request, CallContext context = default) =>
        await planning.DeskAsync(request.MinistryId, context.CancellationToken);

    public async ValueTask<Done> SaveSettingsAsync(SettingsSave request, CallContext context = default)
    {
        await planning.SaveSettingsAsync(StaffId(context), request, context.CancellationToken);
        return new Done();
    }

    public async ValueTask<Done> SaveCampaignAsync(CampaignSave request, CallContext context = default)
    {
        await planning.SaveCampaignAsync(request, context.CancellationToken);
        return new Done();
    }

    public async ValueTask<Done> MoveCampaignAsync(CampaignMove request, CallContext context = default)
    {
        await planning.MoveCampaignAsync(request, context.CancellationToken);
        return new Done();
    }

    public async ValueTask<CampaignDeletion> CampaignDeletionAsync(ThingRef request, CallContext context = default) =>
        await planning.CampaignDeletionAsync(request, context.CancellationToken);

    public async ValueTask<Done> DeleteCampaignAsync(ThingRef request, CallContext context = default)
    {
        await planning.DeleteCampaignAsync(request, context.CancellationToken);
        return new Done();
    }

    public async ValueTask<Done> SaveDayAsync(DaySave request, CallContext context = default)
    {
        await planning.SaveDayAsync(request, context.CancellationToken);
        return new Done();
    }

    public async ValueTask<Done> DeleteDayAsync(ThingRef request, CallContext context = default)
    {
        await planning.DeleteDayAsync(request, context.CancellationToken);
        return new Done();
    }

    public async ValueTask<DayDeletion> DayDeletionAsync(ThingRef request, CallContext context = default) =>
        await planning.DayDeletionAsync(request, context.CancellationToken);

    public async ValueTask<PlanningMarks> PlanningMarksAsync(MinistryRef request, CallContext context = default) =>
        await planning.PlanningMarksAsync(request.MinistryId, context.CancellationToken);

    public async ValueTask<DayPlan> PlanAsync(ThingRef request, CallContext context = default) =>
        await planning.PlanAsync(request, context.CancellationToken);

    public async ValueTask<Done> SaveDraftAsync(DraftSave request, CallContext context = default)
    {
        await planning.SaveDraftAsync(request, context.CancellationToken);
        return new Done();
    }

    public async ValueTask<Published> PublishRoutesAsync(RoutesPublish request, CallContext context = default) =>
        await planning.PublishRoutesAsync(request, context.CancellationToken);

    public async ValueTask<DayRoutes> RoutesAsync(ThingRef request, CallContext context = default) =>
        await planning.RoutesAsync(request, context.CancellationToken);

    public async ValueTask<Done> SaveRouteAsync(RouteSave request, CallContext context = default)
    {
        await planning.SaveRouteAsync(request, context.CancellationToken);
        return new Done();
    }

    public async ValueTask<Done> DeleteRouteAsync(ThingRef request, CallContext context = default)
    {
        await planning.DeleteRouteAsync(request, context.CancellationToken);
        return new Done();
    }

    public async ValueTask<Done> SaveAreaAsync(AreaSave request, CallContext context = default)
    {
        await planning.SaveAreaAsync(request, context.CancellationToken);
        return new Done();
    }

    public async ValueTask<Done> DeleteAreaAsync(ThingRef request, CallContext context = default)
    {
        await planning.DeleteAreaAsync(request, context.CancellationToken);
        return new Done();
    }

    public async ValueTask<CoverageMap> CoverageAsync(CoverageQuery request, CallContext context = default) =>
        await review.CoverageAsync(request, context.CancellationToken);

    public async ValueTask<Expired> ExpireAsync(ExpireCoverage request, CallContext context = default) =>
        await review.ExpireAsync(request, context.CancellationToken);

    public async ValueTask<Expired> UndoExpiryAsync(ExpiryUndo request, CallContext context = default) =>
        await review.UndoExpiryAsync(request, context.CancellationToken);

    public async ValueTask<Totals> TotalsAsync(TotalsQuery request, CallContext context = default) =>
        await review.TotalsAsync(request, context.CancellationToken);

    public async ValueTask<DayBoard> BoardAsync(BoardQuery request, CallContext context = default) =>
        await review.BoardAsync(request, context.CancellationToken);

    public async ValueTask<Reports> ReportsAsync(MinistryRef request, CallContext context = default) =>
        await review.ReportsAsync(request.MinistryId, context.CancellationToken);

    public async ValueTask<Done> ResolveReportAsync(ReportResolve request, CallContext context = default)
    {
        await review.ResolveReportAsync(StaffId(context), request, context.CancellationToken);
        return new Done();
    }

    public async ValueTask<Done> DeleteReportAsync(ThingRef request, CallContext context = default)
    {
        await review.DeleteReportAsync(request, context.CancellationToken);
        return new Done();
    }

    public async ValueTask<FollowUps> FollowUpsAsync(MinistryRef request, CallContext context = default) =>
        await conversations.FollowUpsAsync(request.MinistryId, context.CancellationToken);

    public async ValueTask<Done> FollowUpDoneAsync(FollowUpDone request, CallContext context = default)
    {
        await conversations.FollowUpDoneAsync(request, context.CancellationToken);
        return new Done();
    }

    public async ValueTask<Done> DeleteFollowUpAsync(ThingRef request, CallContext context = default)
    {
        await conversations.DeleteAsync(request, context.CancellationToken);
        return new Done();
    }

    public async ValueTask<Done> DeleteConversationAsync(ThingRef request, CallContext context = default)
    {
        await conversations.DeleteAsync(request, context.CancellationToken);
        return new Done();
    }

    public async ValueTask<PrayerList> PrayerListAsync(MinistryRef request, CallContext context = default) =>
        await conversations.PrayerListAsync(request.MinistryId, context.CancellationToken);

    public async ValueTask<PrayerList> RetiredPrayerAsync(MinistryRef request, CallContext context = default) =>
        await conversations.RetiredAsync(request.MinistryId, context.CancellationToken);

    public async ValueTask<Done> ChangePrayerPointAsync(PrayerPointChange request, CallContext context = default)
    {
        await conversations.ChangeAsync(StaffId(context), request, context.CancellationToken);
        return new Done();
    }

    public async ValueTask<Done> SaveGoalAsync(GoalSave request, CallContext context = default)
    {
        await goals.SaveGoalAsync(request, context.CancellationToken);
        return new Done();
    }

    public async ValueTask<Done> DeleteGoalAsync(ThingRef request, CallContext context = default)
    {
        await goals.DeleteGoalAsync(request, context.CancellationToken);
        return new Done();
    }

    public async ValueTask<Done> SaveBoundaryAsync(BoundarySave request, CallContext context = default)
    {
        await goals.SaveBoundaryAsync(request, context.CancellationToken);
        return new Done();
    }

    public async ValueTask<Done> DeleteBoundaryAsync(ThingRef request, CallContext context = default)
    {
        await goals.DeleteBoundaryAsync(request, context.CancellationToken);
        return new Done();
    }

    public async ValueTask<OldRecordBatch> MarkOldRecordsAsync(OldRecordsMark request, CallContext context = default) =>
        await oldRecords.MarkAsync(StaffId(context), request, context.CancellationToken);

    public async ValueTask<OldRecordBatches> OldRecordBatchesAsync(MinistryRef request, CallContext context = default) =>
        await oldRecords.BatchesAsync(request.MinistryId, context.CancellationToken);

    public async ValueTask<Done> DeleteOldRecordsAsync(ThingRef request, CallContext context = default)
    {
        await oldRecords.DeleteAsync(request, context.CancellationToken);
        return new Done();
    }

    public async ValueTask<SkipLines> SkipsAsync(MinistryRef request, CallContext context = default) =>
        await review.SkipsAsync(request.MinistryId, context.CancellationToken);

    public async ValueTask<Done> ClearSkipAsync(ThingRef request, CallContext context = default)
    {
        await review.ClearSkipAsync(request, context.CancellationToken);
        return new Done();
    }

    public async ValueTask<Exclusions> ExclusionsAsync(MinistryRef request, CallContext context = default) =>
        await review.ExclusionsAsync(request.MinistryId, context.CancellationToken);

    public async ValueTask<Done> SaveZoneAsync(ZoneSave request, CallContext context = default)
    {
        await review.SaveZoneAsync(StaffId(context), request, context.CancellationToken);
        return new Done();
    }

    public async ValueTask<Done> DeleteZoneAsync(ThingRef request, CallContext context = default)
    {
        await review.DeleteZoneAsync(request, context.CancellationToken);
        return new Done();
    }

    public async ValueTask<Done> SaveAddressAsync(AddressSave request, CallContext context = default)
    {
        await review.SaveAddressAsync(StaffId(context), request, context.CancellationToken);
        return new Done();
    }

    public async ValueTask<Done> DeleteAddressAsync(ThingRef request, CallContext context = default)
    {
        await review.DeleteAddressAsync(request, context.CancellationToken);
        return new Done();
    }

    private static Guid StaffId(CallContext context) =>
        context.ServerCallContext?.GetHttpContext().User is { } user && Caller.UserId(user) is { } id
            ? id
            : throw new RpcException(new Status(StatusCode.Unauthenticated, "Sign in first."));
}

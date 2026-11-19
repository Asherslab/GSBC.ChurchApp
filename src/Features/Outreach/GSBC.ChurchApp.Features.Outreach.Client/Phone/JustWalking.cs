using GSBC.ChurchApp.Features.Outreach.Contracts;
using GSBC.ChurchApp.Platform.Common;

namespace GSBC.ChurchApp.Features.Outreach.Client.Phone;

public enum JustWalkStart
{
    Started,
    AlreadyWalking,
    NeedsLocation,
    NoMapsYet,
    OutsideTheArea,
    GettingTheMap,
}

public sealed class JustWalking(OutreachStore store, WhereYouAre where, RegionMaps regions, WalkChoices choices, WalkSession walk, TimeProvider time)
{
    public async Task<JustWalkStart> StartAsync(bool letterboxing)
    {
        if (await walk.LoadAsync() is { Finished: false })
            return JustWalkStart.AlreadyWalking;
        OutreachNow now = await store.LoadAsync();
        if (now.Regions.Count == 0)
            return JustWalkStart.NoMapsYet;
        if ((await where.FindAsync(mayAsk: true)).Point is not { } here)
            return JustWalkStart.NeedsLocation;
        if (RegionMaps.RegionAt(now.Regions, here) is not { } region)
            return JustWalkStart.OutsideTheArea;
        if (!(await regions.OnPhoneAsync(region)).Kept)
            await regions.KeepAsync(region, false);
        if (await regions.GraphAsync(region) is null)
            return JustWalkStart.GettingTheMap;
        IReadOnlyList<string> carried = WalkPlanning.Carried(now, await choices.CarryingAsync(), ChurchTime.Today(time));
        await walk.StartAsync(WalkStart.JustWalk(carried, region, letterboxing));
        return JustWalkStart.Started;
    }

    public static string? Problem(JustWalkStart result) => result switch
    {
        JustWalkStart.AlreadyWalking => "You're on a walk already. Finish it before starting another.",
        JustWalkStart.NeedsLocation => "The app needs your location to follow your walk. Turn it on in Settings, then try again.",
        JustWalkStart.NoMapsYet => "There are no outreach maps yet. Staff add them in the admin panel.",
        JustWalkStart.OutsideTheArea => "You're outside the church's outreach maps, so the app can't follow a walk here.",
        JustWalkStart.GettingTheMap => "Getting the map for where you are. Try again in a moment.",
        _ => null,
    };
}

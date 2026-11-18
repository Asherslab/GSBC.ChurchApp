using GSBC.ChurchApp.Features.Outreach.Api.Data;
using GSBC.ChurchApp.Features.Outreach.Contracts;

namespace GSBC.ChurchApp.Features.Outreach.Api;

internal sealed record AreaDone(int Letterboxes, int Done);

internal interface IGoalProgress
{
    Task<AreaDone?> AreaAsync(GoalRecord goal, DateTime since, CancellationToken cancellationToken);
}

internal sealed class NoGoalProgressYet : IGoalProgress
{
    public Task<AreaDone?> AreaAsync(GoalRecord goal, DateTime since, CancellationToken cancellationToken) => Task.FromResult<AreaDone?>(null);
}

internal static class GoalRules
{
    public const int ShownAfterReachedDays = 14;
    private const int LargestTarget = 1_000_000;

    public static string? WhyNot(Goal goal, DateOnly? starts, DateOnly? target) =>
        OutreachRules.Clip(goal.Name, OutreachRules.LongestName).Length == 0 ? "Give the goal a name."
        : goal.Area.Count > 0 && !OutreachRules.IsAPolygon(goal.Area) ? "Draw the goal's area with at least three points."
        : !Enum.IsDefined(goal.Counts) ? "Choose what the goal counts."
        : goal.Counts == GoalCounts.Nothing && goal.Area.Count == 0 ? "A goal is an area to cover, a number to reach, or both."
        : goal.Counts != GoalCounts.Nothing && goal.Target is < 1 or > LargestTarget ? $"Aim for between 1 and {LargestTarget:N0}."
        : goal.TargetOn.Length > 0 && target is null ? "Choose the date to reach it by."
        : starts is { } from && target is { } to && to < from ? "A goal is reached on or after the day it starts."
        : null;

    public static void WorkOut(GoalRecord goal, AreaDone? area, int counted, DateOnly today, DateTime now)
    {
        List<double> shares = [];
        if (goal.AreaLats.Count > 0)
        {
            (goal.AreaLetterboxes, goal.AreaLetterboxesDone) = area is null ? (0, 0) : (area.Letterboxes, Math.Min(area.Done, area.Letterboxes));
            shares.Add(goal.AreaLetterboxes == 0 ? 0 : (double)goal.AreaLetterboxesDone / goal.AreaLetterboxes);
        }
        goal.Counted = counted;
        if (goal.Counts != GoalCounts.Nothing && goal.Target > 0)
            shares.Add((double)counted / goal.Target);
        goal.Share = Math.Clamp(shares.Count == 0 ? 0 : shares.Min(), 0, 1);
        if (goal.ReachedOn is null && goal.Share >= 1)
            goal.ReachedOn = today;
        goal.OnPaceFor = goal.ReachedOn is null && goal.TargetOn is not null ? PaceFor(goal.StartsOn, goal.Share, today) : null;
        goal.WorkedOutAt = now;
    }

    public static DateOnly? PaceFor(DateOnly starts, double share, DateOnly today)
    {
        if (share <= 0 || today <= starts)
            return null;
        double days = (today.DayNumber - starts.DayNumber) / share;
        return days > 36500 ? null : starts.AddDays((int)Math.Ceiling(days));
    }

    public static bool Shown(GoalRecord goal, DateOnly today) => goal.ReachedOn is not { } reached || reached.AddDays(ShownAfterReachedDays) >= today;
}

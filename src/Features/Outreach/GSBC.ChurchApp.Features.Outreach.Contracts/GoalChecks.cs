namespace GSBC.ChurchApp.Features.Outreach.Contracts;

public static class GoalChecks
{
    public const int LargestTarget = 1_000_000;

    public static string? WhyNot(Goal goal, DateOnly? starts, DateOnly? target) =>
        OutreachRules.Clip(goal.Name, OutreachRules.LongestName).Length == 0 ? "Give the goal a name."
        : goal.Area.Count > 0 && !OutreachRules.IsAPolygon(goal.Area) ? "Draw the goal's area with at least three points."
        : !Enum.IsDefined(goal.Counts) ? "Choose what the goal counts."
        : goal is { Counts: GoalCounts.Nothing, Area.Count: 0 } ? "A goal is an area to cover, a number to reach, or both."
        : goal.Counts != GoalCounts.Nothing && goal.Target is < 1 or > LargestTarget ? $"Aim for between 1 and {LargestTarget:N0}."
        : goal.TargetOn.Length > 0 && target is null ? "Choose the date to reach it by."
        : starts is { } from && target is { } to && to < from ? "A goal is reached on or after the day it starts."
        : null;
}

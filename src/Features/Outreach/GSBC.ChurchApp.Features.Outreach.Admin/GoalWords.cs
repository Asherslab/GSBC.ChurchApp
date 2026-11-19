using GSBC.ChurchApp.Features.Outreach.Client;
using GSBC.ChurchApp.Features.Outreach.Contracts;

namespace GSBC.ChurchApp.Features.Outreach.Admin;

public enum GoalPace
{
    NoDate,
    NotYet,
    OnPace,
    Behind,
    Reached,
}

public enum GoalSection
{
    Behind,
    OnPace,
    TooEarly,
    NoDate,
    Reached,
}

public static class GoalWords
{
    public static IEnumerable<IGrouping<GoalSection, Goal>> Sections(IEnumerable<Goal> goals) =>
        goals.OrderBy(goal => goal.TargetOn.Length == 0 ? "9999" : goal.TargetOn).ThenBy(goal => goal.Name, StringComparer.CurrentCulture)
            .GroupBy(SectionOf).OrderBy(section => section.Key);

    public static string SectionName(GoalSection section) => section switch
    {
        GoalSection.Behind => "Behind",
        GoalSection.OnPace => "On pace",
        GoalSection.TooEarly => "Too early to tell",
        GoalSection.NoDate => "No date",
        _ => "Reached",
    };

    private static GoalSection SectionOf(Goal goal) => Pace(goal) switch
    {
        GoalPace.Reached => GoalSection.Reached,
        GoalPace.Behind => GoalSection.Behind,
        GoalPace.NoDate => GoalSection.NoDate,
        GoalPace.NotYet => GoalSection.TooEarly,
        _ => GoalSection.OnPace,
    };

    public static bool IsReached(Goal goal) => goal.Standing is { ReachedOn.Length: > 0 };

    public static double Share(Goal goal) => Math.Clamp(goal.Standing?.Share ?? 0, 0, 1);

    public static string Percent(Goal goal) => $"{Math.Floor(Share(goal) * 100):0}%";

    public static GoalPace Pace(Goal goal) =>
        IsReached(goal) ? GoalPace.Reached
        : OutreachRules.DateOf(goal.TargetOn) is not { } target ? GoalPace.NoDate
        : OutreachRules.DateOf(goal.Standing?.OnPaceFor) is not { } pace ? GoalPace.NotYet
        : pace <= target ? GoalPace.OnPace
        : GoalPace.Behind;

    public static string PaceLine(Goal goal) => Pace(goal) switch
    {
        GoalPace.Reached => $"Reached {Day(goal.Standing!.ReachedOn)}",
        GoalPace.OnPace => $"On pace for {Day(goal.Standing!.OnPaceFor)}",
        GoalPace.Behind => $"Behind: at this rate {Day(goal.Standing!.OnPaceFor)}, after {Day(goal.TargetOn)}",
        GoalPace.NotYet => $"Aiming for {Day(goal.TargetOn)}",
        _ => $"Since {Day(goal.StartsOn)}",
    };

    public static double? ExpectedShare(Goal goal, DateOnly today) =>
        OutreachRules.DateOf(goal.StartsOn) is { } starts && OutreachRules.DateOf(goal.TargetOn) is { } target && target > starts && !IsReached(goal)
            ? Math.Clamp((today.DayNumber - starts.DayNumber) / (double)(target.DayNumber - starts.DayNumber), 0, 1)
            : null;

    public static IReadOnlyList<string> Figures(Goal goal)
    {
        GoalStanding standing = goal.Standing ?? new GoalStanding();
        List<string> figures = [];
        if (goal.Area.Count > 0)
            figures.Add($"{OutreachWords.Count(standing.AreaLetterboxesDone)} of {OutreachWords.Plural(standing.AreaLetterboxes, "letterbox", "letterboxes")} in the area");
        if (goal.Counts != GoalCounts.Nothing)
            figures.Add($"{OutreachWords.Count(standing.Counted)} of {OutreachWords.Count(goal.Target)} {Counted(goal.Counts, goal.Target)}");
        return figures;
    }

    public static string WhatItCounts(Goal goal, string campaign)
    {
        string what = (goal.Area.Count > 0, goal.Counts) switch
        {
            (true, GoalCounts.Nothing) => "Every letterbox in its area",
            (true, _) => $"Its area, and {OutreachWords.Count(goal.Target)} {Counted(goal.Counts, goal.Target)}",
            _ => $"{OutreachWords.Count(goal.Target)} {Counted(goal.Counts, goal.Target)}",
        };
        return $"{what} · {campaign} · from {Day(goal.StartsOn)}{(goal.TargetOn.Length > 0 ? $" to {Day(goal.TargetOn)}" : "")}";
    }

    private static string Counted(GoalCounts counts, int howMany) => counts switch
    {
        GoalCounts.Letterboxes => howMany == 1 ? "letterbox" : "letterboxes",
        GoalCounts.Tracts => howMany == 1 ? "tract handed out" : "tracts handed out",
        GoalCounts.Conversations => howMany == 1 ? "conversation" : "conversations",
        _ => "",
    };

    public static string CampaignName(Goal goal, IEnumerable<Campaign> campaigns) =>
        goal.Campaign.Length == 0 ? "Any campaign" : campaigns.FirstOrDefault(campaign => campaign.Id == goal.Campaign)?.Name ?? "A deleted campaign";

    private static string Day(string? iso) => OutreachRules.DateOf(iso) is { } day ? CampaignFacts.Short(day) : "";
}

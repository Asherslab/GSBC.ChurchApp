using System.Globalization;
using GSBC.ChurchApp.Features.Outreach.Contracts;

namespace GSBC.ChurchApp.Features.Outreach.Client.Phone;

public static class GoalWords
{
    private static readonly CultureInfo English = CultureInfo.InvariantCulture;

    public static int Percent(Goal goal) => (int)Math.Floor(Math.Clamp(goal.Standing?.Share ?? 0, 0, 1) * 100);

    public static string Share(Goal goal) => $"{Percent(goal)}%";

    public static string Day(DateOnly day) => day.ToString("d MMMM", English);

    public static string? Area(Goal goal) =>
        GoalChoice.HasArea(goal) && goal.Standing is { AreaLetterboxes: > 0 } standing
            ? $"{OutreachWords.Count(standing.AreaLetterboxesDone)} of {OutreachPhoneWords.Letterboxes(standing.AreaLetterboxes)} in the area"
            : null;

    public static string? Number(Goal goal) => goal.Counts switch
    {
        GoalCounts.Letterboxes => $"{OutreachWords.Count(Counted(goal))} of {OutreachPhoneWords.Letterboxes(goal.Target)}",
        GoalCounts.Tracts => $"{OutreachWords.Count(Counted(goal))} of {OutreachWords.Plural(goal.Target, "tract", "tracts")} handed out",
        GoalCounts.Conversations => $"{OutreachWords.Count(Counted(goal))} of {OutreachWords.Plural(goal.Target, "conversation", "conversations")}",
        _ => null,
    };

    public static string Since(Goal goal) =>
        OutreachRules.DateOf(goal.StartsOn) is { } starts ? $"since {Day(starts)}" : "";

    public static string Pace(Goal goal)
    {
        DateOnly? target = OutreachRules.DateOf(goal.TargetOn);
        if (OutreachRules.DateOf(goal.Standing?.ReachedOn) is { } reached)
            return $"reached on {Day(reached)}";
        if (target is null)
            return Since(goal);
        if (OutreachRules.DateOf(goal.Standing?.OnPaceFor) is not { } pace)
            return $"by {Day(target.Value)}";
        return pace <= target ? $"on pace for {Day(pace)}" : $"at this pace {Day(pace)}, aiming for {Day(target.Value)}";
    }

    public static string Line(Goal goal) => string.Join(" · ", new[] { Share(goal), Pace(goal) }.Where(part => part.Length > 0));

    public static string Detail(Goal goal) => string.Join(" · ", new[] { Area(goal), Number(goal) }.OfType<string>());

    private static int Counted(Goal goal) => goal.Standing?.Counted ?? 0;
}

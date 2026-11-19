using System.Globalization;
using GSBC.ChurchApp.Features.Outreach.Contracts;

namespace GSBC.ChurchApp.Features.Outreach.Client.Phone;

public static class GoalWords
{
    private static readonly CultureInfo English = CultureInfo.InvariantCulture;
    private const char KeptTogether = '\u00A0';

    private static int Percent(Goal goal) => (int)Math.Floor(Math.Clamp(goal.Standing?.Share ?? 0, 0, 1) * 100);

    public static string Share(Goal goal) => $"{Percent(goal)}%";

    private static string Day(DateOnly day, DateOnly today) => day.ToString(day.Year == today.Year ? "d MMMM" : "d MMMM yyyy", English).Replace(' ', KeptTogether);

    private static string? Area(Goal goal) =>
        GoalChoice.HasArea(goal) && goal.Standing is { AreaLetterboxes: > 0 } standing
            ? $"{OutreachWords.Count(standing.AreaLetterboxesDone)} of {OutreachPhoneWords.Letterboxes(standing.AreaLetterboxes)} in the area"
            : null;

    private static string? Number(Goal goal) => goal.Counts switch
    {
        GoalCounts.Letterboxes => $"{OutreachWords.Count(Counted(goal))} of {OutreachPhoneWords.Letterboxes(goal.Target)}",
        GoalCounts.Tracts => $"{OutreachWords.Count(Counted(goal))} of {OutreachWords.Plural(goal.Target, "tract", "tracts")} handed out",
        GoalCounts.Conversations => $"{OutreachWords.Count(Counted(goal))} of {OutreachWords.Plural(goal.Target, "conversation", "conversations")}",
        _ => null,
    };

    public static bool IsBehind(Goal goal) =>
        goal.Standing is not { ReachedOn.Length: > 0 } && OutreachRules.DateOf(goal.Standing?.OnPaceFor) is { } pace && OutreachRules.DateOf(goal.TargetOn) is { } target && pace > target;

    public static double? ExpectedShare(Goal goal, DateOnly today) =>
        OutreachRules.DateOf(goal.StartsOn) is { } starts && OutreachRules.DateOf(goal.TargetOn) is { } target && target > starts && goal.Standing is not { ReachedOn.Length: > 0 }
            ? Math.Clamp((today.DayNumber - starts.DayNumber) / (double)(target.DayNumber - starts.DayNumber), 0, 1)
            : null;

    public static string Since(Goal goal, DateOnly today) =>
        OutreachRules.DateOf(goal.StartsOn) is { } starts ? $"since {Day(starts, today)}" : "";

    public static string Pace(Goal goal, DateOnly today)
    {
        DateOnly? target = OutreachRules.DateOf(goal.TargetOn);
        if (OutreachRules.DateOf(goal.Standing?.ReachedOn) is { } reached)
            return $"reached on {Day(reached, today)}";
        if (target is null)
            return Since(goal, today);
        if (OutreachRules.DateOf(goal.Standing?.OnPaceFor) is not { } pace)
            return $"by {Day(target.Value, today)}";
        return pace <= target ? $"on pace for {Day(pace, today)}" : $"behind: at this pace done by {Day(pace, today)}, aiming for {Day(target.Value, today)}";
    }

    public static string Line(Goal goal, DateOnly today) => string.Join(" · ", new[] { Share(goal), Pace(goal, today) }.Where(part => part.Length > 0));

    public static string Detail(Goal goal) => string.Join(" · ", new[] { Area(goal), Number(goal) }.OfType<string>());

    public static string Campaign(Goal goal, OutreachNow now) =>
        goal.Campaign.Length == 0 ? "Every campaign" : now.CampaignOf(goal.Campaign)?.Name ?? "A campaign that has ended";

    public static string ToGo(Goal goal) =>
        goal.Standing is { AreaLetterboxes: > 0 } standing && GoalChoice.HasArea(goal)
            ? $"{OutreachPhoneWords.Letterboxes(Math.Max(0, standing.AreaLetterboxes - standing.AreaLetterboxesDone))} to go, dotted on the map"
            : "";

    public static string InView(LetterboxTally tally, int restDays) =>
        tally.Letterboxes == 0
            ? "No letterboxes in view"
            : $"{(int)Math.Floor(tally.Share * 100)}% of the {OutreachPhoneWords.Letterboxes(tally.Letterboxes)} in view done in the last {Lately(restDays)}";

    public static string Lately(int restDays) => restDays % 7 == 0 ? OutreachWords.Plural(restDays / 7, "week", "weeks") : OutreachWords.Plural(restDays, "day", "days");

    public static string Shown(IReadOnlyList<string> shown, IReadOnlyList<Campaign> choices)
    {
        List<string> names = [.. choices.Where(campaign => shown.Contains(campaign.Id)).Select(campaign => campaign.Name)];
        return names.Count switch
        {
            0 => "Streets done lately and what's still open",
            1 => names[0],
            _ => $"{string.Join(", ", names[..^1])} and {names[^1]}",
        };
    }

    private static int Counted(Goal goal) => goal.Standing?.Counted ?? 0;
}

using System.Globalization;
using GSBC.ChurchApp.Features.Outreach.Contracts;

namespace GSBC.ChurchApp.Features.Outreach.Admin;

public sealed class GoalForm
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    public string Name { get; set; } = "";
    public string Campaign { get; set; } = "";
    public GoalCounts Counts { get; set; }
    public string Target { get; set; } = "";
    public string Starts { get; set; } = "";
    public string Ends { get; set; } = "";
    public IReadOnlyList<GeoPoint> Area { get; set; } = [];

    public static GoalForm Of(Goal goal) => new()
    {
        Name = goal.Name,
        Campaign = goal.Campaign,
        Counts = goal.Counts,
        Target = goal.Counts == GoalCounts.Nothing ? "" : goal.Target.ToString(Invariant),
        Starts = goal.StartsOn,
        Ends = goal.TargetOn,
        Area = goal.Area,
    };

    public bool Same(GoalForm other) =>
        (Name.Trim(), Campaign, Counts, Counts == GoalCounts.Nothing ? "" : Target.Trim(), Starts, Ends)
        == (other.Name.Trim(), other.Campaign, other.Counts, other.Counts == GoalCounts.Nothing ? "" : other.Target.Trim(), other.Starts, other.Ends)
        && Area.Select(point => (point.Lat, point.Lng)).SequenceEqual(other.Area.Select(point => (point.Lat, point.Lng)));

    public string? TargetProblem =>
        Counts != GoalCounts.Nothing && Target.Trim().Length > 0 && Int(Target) is not (>= 1 and <= GoalChecks.LargestTarget)
            ? $"Give a whole number from 1 to {GoalChecks.LargestTarget:N0}."
            : null;

    public string? Blocked(DateOnly today) =>
        Counts != GoalCounts.Nothing && Target.Trim().Length == 0 ? "Enter the number to reach."
        : TargetProblem ?? GoalChecks.WhyNot(Into(new Goal()), OutreachRules.DateOf(Starts) ?? today, OutreachRules.DateOf(Ends));

    public Goal Into(Goal from) => new()
    {
        Id = from.Id,
        Name = Name.Trim(),
        Campaign = Campaign,
        Area = [.. Area],
        Counts = Counts,
        Target = Counts == GoalCounts.Nothing ? 0 : Int(Target) ?? 0,
        StartsOn = Starts,
        TargetOn = Ends,
        Regions = from.Regions,
        Standing = from.Standing,
    };

    private static int? Int(string text) => int.TryParse(text.Trim(), NumberStyles.AllowThousands, CultureInfo.GetCultureInfo("en-AU"), out int value) ? value : null;
}

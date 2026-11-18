using GSBC.ChurchApp.Features.Outreach.Api.Data;
using GSBC.ChurchApp.Features.Outreach.Contracts;
using GSBC.ChurchApp.Features.Outreach.Maps.Contracts;

namespace GSBC.ChurchApp.Features.Outreach.Api.Tests;

public sealed class GoalRulesTests
{
    private static readonly DateOnly Start = new(2026, 11, 1);
    private static readonly DateTime Now = new(2026, 11, 18, 0, 0, 0, DateTimeKind.Utc);

    private static GoalRecord Goal(GoalCounts counts = GoalCounts.Letterboxes, int target = 1000, bool area = false) => new()
    {
        Counts = counts, Target = target, StartsOn = Start, AreaLats = area ? [0, 0, 1] : [], AreaLngs = area ? [0, 1, 1] : [],
    };

    [Fact]
    public void AGoalWithAnAreaAndANumberIsOnlyAsFarAlongAsItsSlowerHalf()
    {
        GoalRecord goal = Goal(area: true);

        GoalRules.WorkOut(goal, new AreaDone(400, 100), 800, Start.AddDays(10), Now);

        Assert.Equal(0.25, goal.Share);
        Assert.Null(goal.ReachedOn);
    }

    [Fact]
    public void AReachedGoalStaysReachedAndLeavesTheFeedTwoWeeksLater()
    {
        GoalRecord goal = Goal(target: 100);
        DateOnly reached = Start.AddDays(5);

        GoalRules.WorkOut(goal, null, 120, reached, Now);
        GoalRules.WorkOut(goal, null, 120, reached.AddDays(3), Now);

        Assert.Equal(reached, goal.ReachedOn);
        Assert.True(GoalRules.Shown(goal, reached.AddDays(GoalRules.ShownAfterReachedDays)));
        Assert.False(GoalRules.Shown(goal, reached.AddDays(GoalRules.ShownAfterReachedDays + 1)));
    }

    [Fact]
    public void PaceProjectsTheDayAtTheRateSoFar()
    {
        Assert.Equal(Start.AddDays(40), GoalRules.PaceFor(Start, 0.25, Start.AddDays(10)));
        Assert.Null(GoalRules.PaceFor(Start, 0, Start.AddDays(10)));
        Assert.Null(GoalRules.PaceFor(Start, 0.5, Start));
    }

    [Fact]
    public void AGoalIsAnAreaANumberOrBoth()
    {
        Assert.NotNull(GoalChecks.WhyNot(new Goal { Name = "Nothing", Counts = GoalCounts.Nothing }, Start, null));
        Assert.NotNull(GoalChecks.WhyNot(new Goal { Name = "No target", Counts = GoalCounts.Tracts }, Start, null));
        Assert.Null(GoalChecks.WhyNot(new Goal { Name = "Tracts", Counts = GoalCounts.Tracts, Target = 5000 }, Start, null));
        Assert.NotNull(GoalChecks.WhyNot(new Goal { Name = "Backwards", Counts = GoalCounts.Tracts, Target = 5, TargetOn = "2026-10-01" }, Start, new DateOnly(2026, 10, 1)));
    }

    [Fact]
    public void AnAreaTakesEverySquareItTouches()
    {
        RegionSquare[] squares =
        [
            new("inside", 0, 0, 10, 10), new("holds-it", -50, -50, 50, 50), new("crossed", 4, 20, 6, 30), new("far", 100, 100, 110, 110),
        ];
        List<GeoPoint> area =
        [
            new() { Lat = 2, Lng = 2 }, new() { Lat = 2, Lng = 40 }, new() { Lat = 8, Lng = 40 }, new() { Lat = 8, Lng = 2 },
        ];
        List<GeoPoint> thinBar = [new() { Lat = 5, Lng = -100 }, new() { Lat = 5.1, Lng = 100 }, new() { Lat = 5.2, Lng = -100 }];

        Assert.Equal(["crossed", "holds-it", "inside"], AreaRules.SquaresTouched(area, squares));
        Assert.Contains("crossed", AreaRules.SquaresTouched(thinBar, [squares[2]]));
    }
}

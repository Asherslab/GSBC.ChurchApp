using GSBC.ChurchApp.Features.Outreach.Client.Phone;
using GSBC.ChurchApp.Features.Outreach.Contracts;

namespace GSBC.ChurchApp.Features.Outreach.Client.Tests;

public sealed class GoalChoiceTests
{
    private static readonly DateOnly Today = new(2026, 12, 1);

    [Fact]
    public void TheGoalForWhatYouCarryLeadsAndAReachedGoalNeverLeadsAnOpenOne()
    {
        Goal easter = Named("Easter", "easter");
        Goal reached = Named("Reached", "carols");
        reached.Standing = new GoalStanding { Share = 1, ReachedOn = "2026-11-28" };
        Goal anyCampaign = Named("Any", "");
        Goal carols = Named("Carols", "carols");
        carols.TargetOn = "2026-12-20";

        GoalsShown shown = GoalChoice.For([easter, reached, anyCampaign, carols], ["carols"], null, Today);

        Assert.Same(carols, shown.Featured);
        Assert.Equal([anyCampaign, easter, reached], shown.Others);
    }

    [Fact]
    public void AReachedGoalShowsForTwoWeeksAndAGoalNotYetStartedDoesNotShow()
    {
        Goal reached = Named("Reached", "");
        reached.Standing = new GoalStanding { Share = 1, ReachedOn = "2026-11-17" };
        Goal later = Named("Later", "");
        later.StartsOn = "2026-12-05";

        Assert.True(GoalChoice.Shown(reached, Today));
        Assert.False(GoalChoice.Shown(reached, Today.AddDays(1)));
        Assert.False(GoalChoice.Shown(later, Today));
        Assert.Equal(GoalsShown.None, GoalChoice.For([later], [], null, Today));
    }

    [Fact]
    public void AGoalBehindItsTargetSaysWhenItWouldBeReachedAndWhatItAimsFor()
    {
        Goal goal = Named("Carols", "carols");
        goal.TargetOn = "2026-12-20";
        goal.Standing = new GoalStanding { Share = 0.625, OnPaceFor = "2027-01-04" };

        Assert.Equal("62% · behind: at this pace done by 4 January 2027, aiming for 20 December", GoalWords.Line(goal, Today).Replace('\u00A0', ' '));
        goal.Standing.OnPaceFor = "2026-12-14";
        Assert.Equal("62% · on pace for 14 December", GoalWords.Line(goal, Today).Replace('\u00A0', ' '));
    }

    private static Goal Named(string name, string campaign) => new() { Id = name, Name = name, Campaign = campaign, StartsOn = "2026-11-01", Standing = new GoalStanding() };
}

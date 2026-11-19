using GSBC.ChurchApp.Features.Outreach.Admin;
using GSBC.ChurchApp.Features.Outreach.Contracts;
using PhoneGoalWords = GSBC.ChurchApp.Features.Outreach.Client.Phone.GoalWords;

namespace GSBC.ChurchApp.Features.Outreach.Client.Tests;

public sealed class GoalWordsTests
{
    [Fact]
    public void AGoalWithADateIsOnPaceBehindOrReachedAndHasATickWhereItShouldBe()
    {
        Goal onPace = Dated(onPaceFor: "2026-11-30");
        Goal behind = Dated(onPaceFor: "2027-01-14");
        Goal reached = Dated(onPaceFor: "", reachedOn: "2026-11-02");

        Assert.Equal(GoalPace.OnPace, GoalWords.Pace(onPace));
        Assert.Equal(GoalPace.Behind, GoalWords.Pace(behind));
        Assert.Equal(GoalPace.Reached, GoalWords.Pace(reached));
        Assert.Null(PhoneGoalWords.ExpectedShare(reached, new DateOnly(2026, 11, 18)));
        Assert.Equal(0.5, PhoneGoalWords.ExpectedShare(onPace, new DateOnly(2026, 11, 12)));
    }

    [Fact]
    public void GoalsAreListedBehindFirstWithReachedOnesLast()
    {
        Goal behind = Dated(onPaceFor: "2027-01-14");
        Goal onPace = Dated(onPaceFor: "2026-11-30");
        Goal tooEarly = Dated(onPaceFor: "");
        Goal noDate = new() { Name = "200 conversations", StartsOn = "2026-09-01" };
        Goal reached = Dated(onPaceFor: "", reachedOn: "2026-11-02");

        IEnumerable<(GoalSection, Goal)> listed = GoalWords.Sections([reached, noDate, onPace, tooEarly, behind]).SelectMany(section => section.Select(goal => (section.Key, goal)));

        Assert.Equal(
            [(GoalSection.Behind, behind), (GoalSection.OnPace, onPace), (GoalSection.TooEarly, tooEarly), (GoalSection.NoDate, noDate), (GoalSection.Reached, reached)],
            listed);
    }

    [Fact]
    public void AnAreaGoalNeedsNoNumberButANumberGoalNeedsOne()
    {
        DateOnly today = new(2026, 11, 18);
        List<GeoPoint> area = [new() { Lat = -27.34, Lng = 152.96 }, new() { Lat = -27.35, Lng = 152.96 }, new() { Lat = -27.35, Lng = 152.97 }];

        Assert.Null(new GoalForm { Name = "Albany Creek north", Area = area }.Blocked(today));
        Assert.Equal("Enter the number to reach.", new GoalForm { Name = "Tracts", Counts = GoalCounts.Tracts }.Blocked(today));
        Assert.Null(new GoalForm { Name = "Tracts", Counts = GoalCounts.Tracts, Target = "5,000" }.Blocked(today));
        Assert.Equal(5000, new GoalForm { Name = "Tracts", Counts = GoalCounts.Tracts, Target = "5,000" }.Into(new Goal()).Target);
        Assert.NotNull(new GoalForm { Name = "Nothing" }.Blocked(today));
    }

    private static Goal Dated(string onPaceFor, string reachedOn = "") => new()
    {
        Name = "Albany Creek north",
        StartsOn = "2026-10-01",
        TargetOn = "2026-12-24",
        Standing = new GoalStanding { OnPaceFor = onPaceFor, ReachedOn = reachedOn, Share = 0.62 },
    };
}

using GSBC.ChurchApp.Features.Outreach.Api.Data;
using GSBC.ChurchApp.Features.Outreach.Contracts;

namespace GSBC.ChurchApp.Features.Outreach.Api.Tests;

public sealed class TotalsRulesTests
{
    private static readonly DateTime Now = new(2026, 11, 14, 0, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void EveryoneSignedInIsNamedAndTractsAndConversationsCountFromEveryWay()
    {
        Guid ruth = Guid.NewGuid();
        Guid sam = Guid.NewGuid();
        OutreachDone done = new(
            [
                new WalkRecord { UserId = ruth, Letterboxes = 10, Tracts = 2, Conversations = 1, StartedAt = Now },
                new WalkRecord { Letterboxes = 5, Conversations = 1, StartedAt = Now },
            ],
            [new LogRecord { UserId = sam, Tracts = 6, On = new DateOnly(2026, 11, 13), At = Now }],
            [new ConversationRecord { UserId = sam, At = Now }]);

        (List<WalkerTotal> named, WalkerTotal anonymous) = TotalsRules.Walkers(done, new Dictionary<Guid, string> { [ruth] = "Ruth Jones", [sam] = "Sam Smith" });

        Assert.Equal([("Ruth J.", 12, 1), ("Sam S.", 6, 1)], named.Select(total => (total.Name, total.Tracts, total.Conversations)));
        Assert.Equal(5, anonymous.Letterboxes);
        Assert.Equal(23, TotalsRules.Tracts(done));
        Assert.Equal(3, TotalsRules.Conversations(done));
    }

    [Fact]
    public void LoggedOutreachFallsInTheWeekItWasHandedOutAndIsCountedApartFromWalks()
    {
        OutreachDone done = new([], [new LogRecord { Tracts = 6, On = new DateOnly(2026, 11, 3), At = Now }], []);

        TotalsRow row = Assert.Single(TotalsRules.Rows(done, TotalsBy.Week));

        Assert.Equal("2 Nov 2026", row.Label);
        Assert.Equal(6, row.Tracts);
        Assert.Equal(6, row.TractsLogged);
    }
}

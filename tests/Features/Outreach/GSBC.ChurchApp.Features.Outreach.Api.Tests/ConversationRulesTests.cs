using GSBC.ChurchApp.Features.Outreach.Api.Data;
using GSBC.ChurchApp.Features.Outreach.Contracts;

namespace GSBC.ChurchApp.Features.Outreach.Api.Tests;

public sealed class ConversationRulesTests
{
    private static readonly DateTime Now = new(2026, 11, 18, 0, 0, 0, DateTimeKind.Utc);

    [Theory]
    [InlineData(true, true, "0400 000 000", true)]
    [InlineData(true, false, "0400 000 000", false)]
    [InlineData(false, true, "0400 000 000", false)]
    [InlineData(true, true, "  ", false)]
    public void AContactIsKeptOnlyWhenTheyAskedAndAgreed(bool wanted, bool consent, string contact, bool kept)
    {
        ConversationRecord conversation = new();

        ConversationRules.Apply(conversation, new Conversation { FollowUpWanted = wanted, Consent = consent, Contact = contact });

        Assert.Equal(kept, conversation.FollowUpWanted);
        Assert.Equal(kept ? contact : "", conversation.Contact);
    }

    [Fact]
    public void AnEditFromThePhoneKeepsTheContactItNeverHadAndUntickingDropsIt()
    {
        ConversationRecord conversation = new();
        ConversationRules.Apply(conversation, new Conversation { FollowUpWanted = true, Consent = true, Contact = "sam@example.org", PrayerPoint = "Her mum" });

        ConversationRules.Apply(conversation, new Conversation { FollowUpWanted = true, Consent = true, PrayerPoint = "Her mum's surgery" });
        Assert.Equal("sam@example.org", conversation.Contact);
        Assert.Equal("Her mum's surgery", conversation.PrayerPoint);

        ConversationRules.Apply(conversation, new Conversation { FollowUpWanted = false, PrayerPoint = "Her mum's surgery" });
        Assert.False(conversation.FollowUpWanted);
        Assert.Empty(conversation.Contact);
    }

    [Fact]
    public void ThePrayerListHoldsUnretiredPointsWithinTheMonthsSet()
    {
        ConversationRecord recent = new() { PrayerPoint = "Work", At = Now.AddMonths(-2) };
        ConversationRecord old = new() { PrayerPoint = "Work", At = Now.AddMonths(-7) };
        ConversationRecord retired = new() { PrayerPoint = "Work", At = Now.AddDays(-1), RetiredAt = Now };
        ConversationRecord noPoint = new() { At = Now.AddDays(-1) };

        Assert.Equal([true, false, false, false],
            new[] { recent, old, retired, noPoint }.Select(conversation => ConversationRules.OnPrayerList(conversation, Now, 6)));
        Assert.True(ConversationRules.OnPrayerList(old, Now, 12));
    }

    [Fact]
    public void RetiringAndAnsweringAreUndoneByMarkingAgain()
    {
        ConversationRecord point = new() { PrayerPoint = "A new job" };
        Guid admin = Guid.NewGuid();

        ConversationRules.Mark(point, new PrayerPointMark { Retired = true, Answered = true, Answer = "Started Monday" }, admin, Now);
        Assert.Equal((Now, admin, Now, "Started Monday"), (point.RetiredAt, point.RetiredBy, point.AnsweredAt, point.Answer));

        ConversationRules.Mark(point, new PrayerPointMark(), admin, Now.AddDays(1));
        Assert.Equal((null, null, null, ""), (point.RetiredAt, point.RetiredBy, point.AnsweredAt, point.Answer));
    }

    [Fact]
    public void AConversationsTimeIsNeverInTheFutureOrMoreThanAWeekBack()
    {
        Assert.Equal(Now, ConversationRules.WhenSaid(Now.AddHours(3), Now));
        Assert.Equal(Now.AddDays(-8), ConversationRules.WhenSaid(Now.AddDays(-40), Now));
        Assert.Equal(Now.AddDays(-2), ConversationRules.WhenSaid(Now.AddDays(-2), Now));
    }

    [Fact]
    public void LoggedOutreachIsForTheLastWeekButAnOldLogCanStillBeEdited()
    {
        DateOnly today = new(2026, 11, 18);

        Assert.Null(LogRules.WhyNot(new LoggedOutreach { On = "2026-11-11", Tracts = 6 }, today, null));
        Assert.NotNull(LogRules.WhyNot(new LoggedOutreach { On = "2026-11-10", Tracts = 6 }, today, null));
        Assert.NotNull(LogRules.WhyNot(new LoggedOutreach { On = "2026-11-19", Tracts = 6 }, today, null));
        Assert.Null(LogRules.WhyNot(new LoggedOutreach { On = "2026-10-01", Tracts = 9 }, today, new DateOnly(2026, 10, 1)));
        Assert.NotNull(LogRules.WhyNot(new LoggedOutreach { On = "2026-11-18", Tracts = -1 }, today, null));
    }
}

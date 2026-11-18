using GSBC.ChurchApp.Features.Notifications.Contracts;

namespace GSBC.ChurchApp.Features.Notifications.Api.Tests;

public sealed class ReadWhenSeenTests
{
    private const string Post = "/news/01a1eda9-46a7-7184-97e5-824f8dd62c29";

    [Fact]
    public void OpeningTheThingANotificationIsAboutReadsItButOpeningItsListDoesNot()
    {
        InboxItem about = new() { Id = "a", Link = Post };

        Assert.True(ReadWhenSeen.IsAbout(about, "news/01a1eda9-46a7-7184-97e5-824f8dd62c29"));
        Assert.True(ReadWhenSeen.IsAbout(about, "News/01A1EDA9-46a7-7184-97e5-824f8dd62c29?from=home"));
        Assert.True(ReadWhenSeen.IsAbout(new InboxItem { Id = "b", Link = "/event/7?on=2026-11-20" }, "event/7"));
        Assert.False(ReadWhenSeen.IsAbout(about, "news"));
        Assert.False(ReadWhenSeen.IsAbout(about, ""));
        Assert.False(ReadWhenSeen.IsAbout(about, "news/01a1eda2-3db5-7fe1-bfda-a21021eb42f5"));
    }

    [Fact]
    public void SomethingWaitingOnYouANotificationWithoutALinkAndAdminPanelWorkStayUnread()
    {
        Assert.False(ReadWhenSeen.IsAbout(new InboxItem { Id = "a", Link = Post, Waiting = true }, Post));
        Assert.False(ReadWhenSeen.IsAbout(new InboxItem { Id = "b", Link = "/feedback", InAdminPanel = true }, "feedback"));
        Assert.False(ReadWhenSeen.IsAbout(new InboxItem { Id = "c" }, ""));
        Assert.False(ReadWhenSeen.IsAbout(new InboxItem { Id = "d", Link = "/" }, ""));
    }
}

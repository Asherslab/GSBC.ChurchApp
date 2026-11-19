using GSBC.ChurchApp.Features.Outreach.Client.Phone;
using GSBC.ChurchApp.Features.Outreach.Contracts;
using GSBC.ChurchApp.Features.Outreach.Maps.Contracts;
using GSBC.ChurchApp.Platform.Client.Access;
using GSBC.ChurchApp.Platform.Permissions;

namespace GSBC.ChurchApp.Features.Outreach.Client.Tests;

public sealed class OutreachEntriesTests
{
    private static readonly string General = OutreachCampaigns.GeneralId.ToString();

    [Fact]
    public async Task EachSpokeOnAWalkIsAConversationTheSheetFillsIn()
    {
        Phone phone = new();
        OutreachRegion region = (await phone.Store.LoadAsync()).Regions[0];
        await phone.Walk.StartAsync(WalkStart.JustWalk([General], region, letterboxing: false));
        await phone.Actions.SpokeAsync();

        await phone.Actions.ConversationAsync(new ConversationDraft([WhatHappened.PrayedWithThem], "Mel", "Her mum is in hospital."));

        List<Conversation> sent = Sent<Conversation>(phone, "RecordConversation");
        Assert.Single(sent.Select(conversation => conversation.Id).Distinct());
        Assert.Equal(phone.Walk.Current!.WalkId, sent[^1].WalkId);
        Assert.Equal(General, sent[^1].Campaign);
        Assert.Equal(1, phone.Walk.Current.Conversations);
        Assert.Equal("Mel", Assert.Single((await phone.Entries.LoadAsync()).Of(sent[^1].WalkId)).FirstName);
    }

    [Fact]
    public async Task TakingBackASpokeForgetsItsConversation()
    {
        Phone phone = new();
        OutreachRegion region = (await phone.Store.LoadAsync()).Regions[0];
        await phone.Walk.StartAsync(WalkStart.JustWalk([General], region, letterboxing: true));
        await phone.Actions.SpokeAsync();

        await phone.Actions.UndoAsync();

        Assert.Equal(Sent<Conversation>(phone, "RecordConversation").Single().Id, Sent<MarkRef>(phone, "ForgetConversation").Single().Id);
        Assert.Equal(0, phone.Walk.Current!.Conversations);
        Assert.Empty((await phone.Entries.LoadAsync()).Conversations);
    }

    [Fact]
    public async Task ContactDetailsGoOnlyWhenTheyAgreedAndNeverStayOnThePhone()
    {
        Phone phone = new();

        await phone.Entries.RecordAsync(new ConversationDraft([WhatHappened.Other], "Sam", "", FollowUpWanted: true, Consent: false, Contact: "0400 000 000"), General);
        await phone.Entries.RecordAsync(new ConversationDraft([WhatHappened.Other], "Ruth", "", FollowUpWanted: true, Consent: true, Contact: "0411 111 111"), General);

        List<Conversation> sent = Sent<Conversation>(phone, "RecordConversation");
        Assert.Equal("", sent[0].Contact);
        Assert.Equal("0411 111 111", sent[1].Contact);
        Assert.All((await phone.Entries.LoadAsync()).Conversations, kept => Assert.Equal("", kept.Contact));
        Assert.DoesNotContain("0411", await phone.Preferences.GetAsync("outreach.mine.kept") ?? "");
    }

    [Fact]
    public async Task DeletingALogTakesItsConversationsWithIt()
    {
        Phone phone = new();
        DateOnly yesterday = phone.Entries.Today.AddDays(-1);

        string id = await phone.Entries.LogAsync(new LogDraft(General, yesterday, 6), [new ConversationDraft([WhatHappened.InvitedToChurch], "Jo")]);
        MyEntries logged = await phone.Entries.LoadAsync();
        await phone.Entries.ForgetLogAsync(id);

        Conversation conversation = Assert.Single(logged.Of(Assert.Single(logged.Logs)));
        Assert.Equal(yesterday, Platform.Common.ChurchTime.DayOf(conversation.At));
        Assert.Equal(6, Sent<LoggedOutreach>(phone, "LogOutreach").Single().Tracts);
        Assert.Equal(id, Sent<MarkRef>(phone, "ForgetLog").Single().Id);
        MyEntries after = await phone.Entries.LoadAsync();
        Assert.Empty(after.Logs);
        Assert.Empty(after.Conversations);
    }

    [Fact]
    public async Task AnEditOnThePhoneShowsUntilTheSyncedCopyIsNewer()
    {
        Phone phone = new();
        OutreachEntries entries = new(phone.Outbox, phone.Preferences, phone.Feeds, new Member(), phone.Clock);
        string id = await entries.RecordAsync(new ConversationDraft([WhatHappened.SharedTheGospel], "Mel"), General);
        Conversation older = new() { Id = id, Campaign = General, FirstName = "Mel (before the edit)" };
        phone.Feeds.Put(OutreachFeeds.Mine, $"conversation/{id}", older, OutreachContractsModel.Instance, phone.Clock.GetUtcNow().UtcTicks - 1);

        Assert.Equal("Mel", Assert.Single((await entries.LoadAsync()).Conversations).FirstName);

        Conversation newer = new() { Id = id, Campaign = General, FirstName = "Mel", AnsweredAt = phone.Clock.GetUtcNow().UtcDateTime };
        phone.Feeds.Put(OutreachFeeds.Mine, $"conversation/{id}", newer, OutreachContractsModel.Instance, phone.Clock.GetUtcNow().UtcTicks + 1);

        Assert.NotNull(Assert.Single((await entries.LoadAsync()).Conversations).AnsweredAt);
    }

    private static List<T> Sent<T>(Phone phone, string method) =>
        [.. phone.Outbox.Sent.Where(write => write.Method.EndsWith("/" + method, StringComparison.Ordinal))
            .Select(write => OutreachContractsModel.Instance.Deserialize<T>(new MemoryStream(write.Body)))];

    private sealed class Member : IAccess
    {
        public event Action? Changed { add { } remove { } }

        public bool SignedIn => true;

        public bool Can(Permission permission, string? objectId = null) => false;

        public bool CanSomewhere(Permission permission) => false;

        public bool CanHere(Permission permission, string objectId) => false;
    }
}

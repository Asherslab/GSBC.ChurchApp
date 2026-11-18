using GSBC.ChurchApp.Features.Outreach.Contracts;

namespace GSBC.ChurchApp.Features.Outreach.Client.Phone;

public sealed class WalkActions(WalkSession walk, OutreachEntries entries, TimeProvider time)
{
    public static readonly TimeSpan SaidFor = TimeSpan.FromSeconds(12);
    private const string TakenBack = "Taken back.";

    private Func<Task<string>>? _undo;
    private DateTimeOffset _saidAt;

    public event Action? Changed;

    public string? Said { get; private set; }

    public string? Brief { get; private set; }

    public bool CanUndo => _undo is not null;

    public async Task NoJunkMailAsync()
    {
        string? marked = await walk.NoJunkMailAsync();
        if (marked is null)
        {
            Say(walk.Progress?.HasFixes == true ? "No letterbox near you on this street. Stand at it and try again." : "The app needs your location to mark a letterbox.", null);
            return;
        }
        string done = $"Marked No junk mail{(walk.NearestAddress(out _) is { Label.Length: > 0 } address ? $" ({address.Label})" : "")}.";
        Say($"{done} It's skipped from now on.", async () =>
        {
            await walk.UndoNoJunkMailAsync(marked);
            return TakenBack;
        }, done);
    }

    public async Task UndoAsync()
    {
        if (_undo is null)
            return;
        Say(await _undo(), null);
    }

    public async Task SpokeAsync()
    {
        await walk.SpokeAsync();
        Say($"Counted. {OutreachWords.Plural(walk.Current?.Conversations ?? 0, "conversation", "conversations")} on this walk.",
            async () => await walk.UnspokeAsync() ? TakenBack : "That conversation was already sent, so it stays counted.");
    }

    public async Task HandedOutAsync()
    {
        await walk.HandedOutAsync();
        Say($"Counted. {OutreachPhoneWords.HandedOut(walk.Current?.Tracts ?? 0)} on this walk.",
            async () => await walk.UnhandedOutAsync() ? TakenBack : "That was already sent, so it stays counted.");
    }

    public async Task LetterboxingAsync(bool on)
    {
        if (walk.Current is not { Finished: false } state || state.Letterboxing == on)
            return;
        await walk.SetLetterboxingAsync(on);
        Say(on ? "Letterboxing. Streets you walk are marked done from here." : "Not letterboxing. Streets you walk aren't marked from here.",
            async () =>
            {
                await walk.SetLetterboxingAsync(!on);
                return TakenBack;
            });
    }

    public async Task<string?> ConversationAsync(ConversationDraft draft, AddressPoint? door = null)
    {
        if (walk.Current is not { } state)
            return null;
        return await entries.RecordAsync(draft, walk.DoorCampaign, state.WalkId, address: door);
    }

    public async Task SkipAsync()
    {
        await walk.SkipThisBitAsync();
        Say("Left open for someone else.", null);
    }

    public async Task PauseAsync(bool paused)
    {
        if (walk.Current is { Finished: false } state && state.Paused != paused)
            await walk.PauseAsync(paused);
    }

    public async Task FinishAsync()
    {
        if (walk.Current is { Finished: false })
            await walk.FinishAsync();
        Forget();
    }

    public void Expire()
    {
        if (Said is not null && time.GetUtcNow() - _saidAt > SaidFor)
            Forget();
    }

    private void Forget()
    {
        if (Said is null)
            return;
        Said = null;
        Brief = null;
        _undo = null;
        Changed?.Invoke();
    }

    private void Say(string said, Func<Task<string>>? undo, string? brief = null)
    {
        Said = said;
        Brief = brief ?? said;
        _undo = undo;
        _saidAt = time.GetUtcNow();
        Changed?.Invoke();
    }
}

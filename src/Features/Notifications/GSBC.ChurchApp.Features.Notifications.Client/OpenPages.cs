using GSBC.ChurchApp.Platform.Client.Modules;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;

namespace GSBC.ChurchApp.Features.Notifications.Client;

public sealed class OpenPages(NavigationManager navigation, Inbox inbox) : IClientStartupTask
{
    public Task RunAsync()
    {
        navigation.LocationChanged += Moved;
        Opened(navigation.Uri);
        return Task.CompletedTask;
    }

    private void Moved(object? sender, LocationChangedEventArgs args) => Opened(args.Location);

    private void Opened(string uri) => _ = inbox.OpenedAsync(navigation.ToBaseRelativePath(uri));
}

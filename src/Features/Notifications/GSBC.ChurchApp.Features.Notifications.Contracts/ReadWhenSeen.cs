using GSBC.ChurchApp.Platform.Contracts.Destinations;

namespace GSBC.ChurchApp.Features.Notifications.Contracts;

public static class ReadWhenSeen
{
    public static bool IsAbout(InboxItem item, string openPath) =>
        item is { Waiting: false, InAdminPanel: false, Link: { } link }
        && DestinationPaths.RouteOf(link) is { Length: > 0 } about
        && string.Equals(about, DestinationPaths.RouteOf("/" + DestinationPaths.Trim(openPath)), StringComparison.OrdinalIgnoreCase);
}

using GSBC.ChurchApp.Features.Outreach.Routing;
using GSBC.ChurchApp.Platform.Ui.Maps;

namespace GSBC.ChurchApp.Features.Outreach.Client.Phone;

public static class WalkTrack
{
    public static IReadOnlyList<MapLine> Lines(IReadOnlyList<GpsFix> fixes, IReadOnlyList<SavedSwitch> switches, IReadOnlyList<DrivenStretch> driven)
    {
        List<MapLine> lines = [];
        List<MapPoint> run = [];
        MapLineStyle? style = null;
        GpsFix? previous = null;
        foreach (GpsFix fix in fixes)
        {
            MapLineStyle now = previous is { } before && driven.Any(stretch => stretch.From < fix.At && stretch.To > before.At)
                ? MapLineStyle.Connector
                : LetterboxingAt(switches, fix.At) ? MapLineStyle.Walk : MapLineStyle.Walked;
            if (style is { } current && now != current && run.Count > 0)
            {
                lines.Add(new MapLine(run, current));
                run = [run[^1]];
            }
            run.Add(new MapPoint(fix.Point.Lat, fix.Point.Lon));
            style = now;
            previous = fix;
        }
        if (style is { } last && run.Count > 1)
            lines.Add(new MapLine(run, last));
        return lines;
    }

    private static bool LetterboxingAt(IReadOnlyList<SavedSwitch> switches, DateTimeOffset at) =>
        switches.LastOrDefault(change => change.At <= at.UtcDateTime) is not { } change || change.On;
}

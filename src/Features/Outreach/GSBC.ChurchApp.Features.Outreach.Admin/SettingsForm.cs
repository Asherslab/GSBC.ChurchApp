using System.Globalization;
using GSBC.ChurchApp.Features.Outreach.Contracts;

namespace GSBC.ChurchApp.Features.Outreach.Admin;

public enum SettingsGroup
{
    Keeping,
    Times,
    Doorknocking,
    Between,
    Length,
    Counting,
    PrayerList,
}

public sealed class SettingsForm
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    public string RestDays { get; set; } = "";
    public string NoJunkMailKeptDays { get; set; } = "";
    public string WalkingKmh { get; set; } = "";
    public string BundleSize { get; set; } = "";
    public string SparePercent { get; set; } = "";
    public string HouseSeconds { get; set; } = "";
    public string UnitSeconds { get; set; } = "";
    public string DoorSeconds { get; set; } = "";
    public string UnitDoorSeconds { get; set; } = "";
    public bool DoorknockInPairs { get; set; }
    public string MaxApproachMetres { get; set; } = "";
    public string MaxConnectorLegMetres { get; set; } = "";
    public string MaxConnectorTotalMetres { get; set; } = "";
    public string SplitJoinMetres { get; set; } = "";
    public string MaxHopMetres { get; set; } = "";
    public string ShortOfPercent { get; set; } = "";
    public string LongOfPercent { get; set; } = "";
    public string FastestKmh { get; set; } = "";
    public string LongestWalkKm { get; set; } = "";
    public string PrayerListMonths { get; set; } = "";

    public static SettingsForm Usual { get; } = Of(OutreachDefaults.Settings());

    public static SettingsForm Of(OutreachSettings settings) => new()
    {
        RestDays = Whole(settings.RestDays),
        NoJunkMailKeptDays = Whole(settings.NoJunkMailKeptDays),
        WalkingKmh = Decimal(settings.WalkingKmh),
        BundleSize = Whole(settings.BundleSize),
        SparePercent = Whole((int)Math.Round(settings.SpareShare * 100)),
        HouseSeconds = Whole(settings.HouseSeconds),
        UnitSeconds = Whole(settings.UnitSeconds),
        DoorSeconds = Whole(settings.DoorSeconds),
        UnitDoorSeconds = Whole(settings.UnitDoorSeconds),
        DoorknockInPairs = settings.DoorknockInPairs,
        MaxApproachMetres = Whole(settings.MaxApproachMetres),
        MaxConnectorLegMetres = Whole(settings.MaxConnectorLegMetres),
        MaxConnectorTotalMetres = Whole(settings.MaxConnectorTotalMetres),
        SplitJoinMetres = Whole(settings.SplitJoinMetres),
        MaxHopMetres = Whole(settings.MaxHopMetres),
        ShortOfPercent = Whole((int)Math.Round(settings.ShortOf * 100)),
        LongOfPercent = Whole((int)Math.Round(settings.LongOf * 100)),
        FastestKmh = Decimal(settings.FastestKmh),
        LongestWalkKm = Whole(settings.LongestWalkKm),
        PrayerListMonths = Whole(settings.PrayerListMonths),
    };

    public string? Problem => Settings(OutreachDefaults.Settings()) is null ? "Fill in every number, using digits." : null;

    public OutreachSettings? Settings(OutreachSettings basis)
    {
        if (!(Int(RestDays) is { } rest && Int(NoJunkMailKeptDays) is { } noJunk && Double(WalkingKmh) is { } pace
              && Int(BundleSize) is { } bundle && Int(SparePercent) is { } spare && Int(HouseSeconds) is { } house && Int(UnitSeconds) is { } unit && Int(DoorSeconds) is { } door
              && Int(UnitDoorSeconds) is { } unitDoor
              && Int(MaxApproachMetres) is { } approach && Int(MaxConnectorLegMetres) is { } leg && Int(MaxConnectorTotalMetres) is { } total
              && Int(SplitJoinMetres) is { } join && Int(MaxHopMetres) is { } hop && Int(ShortOfPercent) is { } shortOf && Int(LongOfPercent) is { } longOf
              && Double(FastestKmh) is { } fastest && Int(LongestWalkKm) is { } longest && Int(PrayerListMonths) is { } prayerMonths))
            return null;
        OutreachSettings settings = OutreachPayloadCopy.Of(basis);
        (settings.RestDays, settings.NoJunkMailKeptDays) = (rest, noJunk);
        (settings.WalkingKmh, settings.BundleSize, settings.HouseSeconds, settings.UnitSeconds) = (pace, bundle, house, unit);
        settings.SpareShare = spare / 100.0;
        (settings.DoorSeconds, settings.UnitDoorSeconds) = (door, unitDoor);
        settings.DoorknockInPairs = DoorknockInPairs;
        (settings.MaxApproachMetres, settings.MaxConnectorLegMetres, settings.MaxConnectorTotalMetres) = (approach, leg, total);
        (settings.SplitJoinMetres, settings.MaxHopMetres, settings.ShortOf, settings.LongOf) = (join, hop, shortOf / 100.0, longOf / 100.0);
        (settings.FastestKmh, settings.LongestWalkKm) = (fastest, longest);
        settings.PrayerListMonths = prayerMonths;
        return settings;
    }

    public static readonly IReadOnlyList<SettingsGroup> Groups = Enum.GetValues<SettingsGroup>();

    public bool Same(SettingsForm other) => Groups.All(group => Same(group, other));

    public bool Same(SettingsGroup group, SettingsForm other) => group switch
    {
        SettingsGroup.Keeping => (RestDays, NoJunkMailKeptDays) == (other.RestDays, other.NoJunkMailKeptDays),
        SettingsGroup.Times => (WalkingKmh, BundleSize, SparePercent, HouseSeconds, UnitSeconds, DoorSeconds, UnitDoorSeconds)
                               == (other.WalkingKmh, other.BundleSize, other.SparePercent, other.HouseSeconds, other.UnitSeconds, other.DoorSeconds, other.UnitDoorSeconds),
        SettingsGroup.Doorknocking => DoorknockInPairs == other.DoorknockInPairs,
        SettingsGroup.Between => (MaxApproachMetres, MaxConnectorLegMetres, MaxConnectorTotalMetres, SplitJoinMetres, MaxHopMetres)
                                 == (other.MaxApproachMetres, other.MaxConnectorLegMetres, other.MaxConnectorTotalMetres, other.SplitJoinMetres, other.MaxHopMetres),
        SettingsGroup.Length => (ShortOfPercent, LongOfPercent) == (other.ShortOfPercent, other.LongOfPercent),
        SettingsGroup.PrayerList => PrayerListMonths == other.PrayerListMonths,
        _ => (FastestKmh, LongestWalkKm) == (other.FastestKmh, other.LongestWalkKm),
    };

    public void Take(SettingsGroup group, SettingsForm from)
    {
        switch (group)
        {
            case SettingsGroup.Keeping:
                (RestDays, NoJunkMailKeptDays) = (from.RestDays, from.NoJunkMailKeptDays);
                break;
            case SettingsGroup.Times:
                (WalkingKmh, BundleSize, SparePercent, HouseSeconds) = (from.WalkingKmh, from.BundleSize, from.SparePercent, from.HouseSeconds);
                (UnitSeconds, DoorSeconds, UnitDoorSeconds) = (from.UnitSeconds, from.DoorSeconds, from.UnitDoorSeconds);
                break;
            case SettingsGroup.Doorknocking:
                DoorknockInPairs = from.DoorknockInPairs;
                break;
            case SettingsGroup.Between:
                (MaxApproachMetres, MaxConnectorLegMetres, MaxConnectorTotalMetres) = (from.MaxApproachMetres, from.MaxConnectorLegMetres, from.MaxConnectorTotalMetres);
                (SplitJoinMetres, MaxHopMetres) = (from.SplitJoinMetres, from.MaxHopMetres);
                break;
            case SettingsGroup.Length:
                (ShortOfPercent, LongOfPercent) = (from.ShortOfPercent, from.LongOfPercent);
                break;
            case SettingsGroup.PrayerList:
                PrayerListMonths = from.PrayerListMonths;
                break;
            default:
                (FastestKmh, LongestWalkKm) = (from.FastestKmh, from.LongestWalkKm);
                break;
        }
    }

    private static string Whole(int value) => value.ToString(Invariant);

    private static string Decimal(double value) => value.ToString("0.##", Invariant);

    private static int? Int(string text) => int.TryParse(text.Trim(), NumberStyles.Integer, Invariant, out int value) ? value : null;

    private static double? Double(string text) => double.TryParse(text.Trim(), NumberStyles.Float, Invariant, out double value) ? value : null;
}

internal static class OutreachPayloadCopy
{
    public static OutreachSettings Of(OutreachSettings settings)
    {
        using MemoryStream stream = new();
        OutreachContractsModel.Instance.Serialize(stream, settings);
        stream.Position = 0;
        return OutreachContractsModel.Instance.Deserialize<OutreachSettings>(stream);
    }
}

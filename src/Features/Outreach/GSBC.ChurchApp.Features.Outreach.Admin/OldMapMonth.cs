using System.Globalization;
using GSBC.ChurchApp.Features.Outreach.Contracts;

namespace GSBC.ChurchApp.Features.Outreach.Admin;

public readonly record struct OldMapMonth(int Year, int Month)
{
    public const int EarliestYear = 2000;
    private const int MiddleDay = 15;
    private static readonly CultureInfo English = CultureInfo.GetCultureInfo("en-AU");

    public static OldMapMonth Of(DateOnly day) => new(day.Year, day.Month);

    public static OldMapMonth LastBefore(DateOnly today) => Of(today.AddMonths(-1));

    public string Words => new DateOnly(Year, Month, 1).ToString("MMMM yyyy", English);

    public bool IsAfter(DateOnly today) => (Year, Month).CompareTo((today.Year, today.Month)) > 0;

    public DateOnly DayFor(DateOnly today)
    {
        DateOnly middle = new(Year, Month, MiddleDay);
        return middle > today ? today : middle;
    }

    public static IReadOnlyList<OldMapMonth> Choices(DateOnly today)
    {
        List<OldMapMonth> months = [];
        for (DateOnly month = new(today.Year, today.Month, 1); month.Year >= EarliestYear; month = month.AddMonths(-1))
            months.Add(Of(month));
        return months;
    }

    public string Value => $"{Year:0000}-{Month:00}";

    public static OldMapMonth? Parse(string value) =>
        DateOnly.TryParseExact($"{value}-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly day) ? Of(day) : null;
}

public static class OldMapWords
{
    public static string Month(string iso) => OutreachRules.DateOf(iso) is { } day ? OldMapMonth.Of(day).Words : "";

    public static string Name(string? mostlyIn, OldMapMonth month) => mostlyIn is { Length: > 0 } place ? $"{place}, {month.Words}" : month.Words;
}

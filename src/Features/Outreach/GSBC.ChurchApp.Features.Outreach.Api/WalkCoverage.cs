using GSBC.ChurchApp.Features.Outreach.Api.Data;
using GSBC.ChurchApp.Features.Outreach.Contracts;

namespace GSBC.ChurchApp.Features.Outreach.Api;

internal static class WalkCoverage
{
    public const string ResentStreetsMarkedDoubtful = "It marks more street done than was walked";

    public static bool Contains(Stretch stretch, CoverageRecord coverage) =>
        stretch.Street == coverage.Street && stretch.Side == coverage.Side && stretch.From <= coverage.From && stretch.To >= coverage.To;

    public static int StreetMetres(IEnumerable<CoverageRecord> coverage) =>
        coverage.GroupBy(record => record.CampaignId).Select(campaign => campaign.Sum(record => record.Metres)).DefaultIfEmpty(0).Max();

    public static List<CoverageRecord> Repeats(IReadOnlyList<CoverageRecord> coverage) =>
        coverage.Where(record => coverage.Any(other => !ReferenceEquals(other, record) && Covers(other, record))).ToList();

    public static int NotDelivered(IEnumerable<CoverageRecord> coverage, IEnumerable<SkipRecord> marks) =>
        marks.Count(mark => coverage.Any(record => record.Street == mark.Street && record.Side == mark.Side && mark.Along >= record.From && mark.Along < record.To));

    private static bool Covers(CoverageRecord wider, CoverageRecord record) =>
        wider.CampaignId == record.CampaignId && wider.Street == record.Street && wider.Side == record.Side && wider.From <= record.From && wider.To >= record.To
        && (wider.From < record.From || wider.To > record.To || wider.Id > record.Id);
}

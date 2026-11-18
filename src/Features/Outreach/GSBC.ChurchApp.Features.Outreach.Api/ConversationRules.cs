using GSBC.ChurchApp.Features.Outreach.Api.Data;
using GSBC.ChurchApp.Features.Outreach.Contracts;

namespace GSBC.ChurchApp.Features.Outreach.Api;

internal static class ConversationRules
{
    private static readonly TimeSpan OldestSent = TimeSpan.FromDays(OutreachRules.LogDaysBack + 1);

    public static void Apply(ConversationRecord into, Conversation asked)
    {
        into.Happened = [.. asked.Happened.Where(Enum.IsDefined).Distinct().Order()];
        into.FirstName = OutreachRules.Clip(asked.FirstName, OutreachRules.LongestFirstName);
        into.PrayerPoint = OutreachRules.Clip(asked.PrayerPoint, OutreachRules.LongestPrayerPoint);
        string given = OutreachRules.Clip(asked.Contact, OutreachRules.LongestContact);
        into.Contact = !asked.FollowUpWanted || !asked.Consent ? ""
            : given.Length > 0 ? given
            : into.Contact;
        into.FollowUpWanted = into.Contact.Length > 0;
        if (asked.Address is { } address && (address.AddressKey != 0 || address.Street.Length > 0))
        {
            into.AtADoor = true;
            (into.AddressKey, into.Region, into.Street, into.Side, into.Along) = (address.AddressKey, address.Region, address.Street, address.Side, address.Along);
            (into.Lat, into.Lng, into.Label) = (address.Point.Lat, address.Point.Lng, OutreachRules.Clip(address.Label, OutreachRules.LongestName));
        }
        if (into.PrayerPoint.Length == 0)
            (into.AnsweredAt, into.Answer) = (null, "");
    }

    public static DateTime WhenSaid(DateTime asked, DateTime now)
    {
        DateTime said = DateTime.SpecifyKind(asked, DateTimeKind.Utc);
        return asked == default || said > now ? now : said < now - OldestSent ? now - OldestSent : said;
    }

    public static bool OnPrayerList(ConversationRecord conversation, DateTime now, int months) =>
        conversation.PrayerPoint.Length > 0 && conversation.RetiredAt is null && conversation.At >= now.AddMonths(-Math.Max(1, months));

    public static void Mark(ConversationRecord conversation, PrayerPointMark mark, Guid? by, DateTime now)
    {
        if (mark.Retired && conversation.RetiredAt is null)
            (conversation.RetiredAt, conversation.RetiredBy) = (now, by);
        else if (!mark.Retired)
            (conversation.RetiredAt, conversation.RetiredBy) = (null, null);
        if (mark.Answered && conversation.PrayerPoint.Length > 0)
            (conversation.AnsweredAt, conversation.Answer) = (conversation.AnsweredAt ?? now, OutreachRules.Clip(mark.Answer, OutreachRules.LongestAnswer));
        else if (!mark.Answered)
            (conversation.AnsweredAt, conversation.Answer) = (null, "");
    }
}

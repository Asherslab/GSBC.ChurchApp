using GSBC.ChurchApp.Platform.Contracts.Tiers;
using ProtoBuf;

namespace GSBC.ChurchApp.Features.Outreach.Contracts;

public enum WhatHappened
{
    SharedTheGospel = 0,
    InvitedToChurch = 1,
    PrayedWithThem = 2,
    Other = 3,
}

[ProtoContract]
public sealed class Conversation
{
    [ProtoMember(1)] public string Id { get; set; } = "";
    [ProtoMember(2)] public DateTime At { get; set; }
    [ProtoMember(3)] public string Campaign { get; set; } = "";
    [ProtoMember(4)] public string WalkId { get; set; } = "";
    [ProtoMember(5)] public string LogId { get; set; } = "";
    [ProtoMember(6)] public AddressPoint? Address { get; set; }
    [ProtoMember(7)] public List<WhatHappened> Happened { get; set; } = [];
    [ProtoMember(8)] public string FirstName { get; set; } = "";
    [ProtoMember(9)] public string PrayerPoint { get; set; } = "";
    [ProtoMember(10)] public bool FollowUpWanted { get; set; }
    [ProtoMember(11)] public bool Consent { get; set; }
    [ProtoMember(12)] public string Contact { get; set; } = "";
    [ProtoMember(13)] public DateTime? RetiredAt { get; set; }
    [ProtoMember(14)] public DateTime? AnsweredAt { get; set; }
    [ProtoMember(15)] public string Answer { get; set; } = "";
    [ProtoMember(16)] public DateTime? FollowedUpAt { get; set; }
}

[ProtoContract]
public sealed class PrayerPointMark
{
    [ProtoMember(1)] public string Id { get; set; } = "";
    [ProtoMember(2)] public bool Retired { get; set; }
    [ProtoMember(3)] public bool Answered { get; set; }
    [ProtoMember(4)] public string Answer { get; set; } = "";
}

[ProtoContract]
public sealed class PrayerPointChange : IScopedRequest
{
    [ProtoMember(1)] public string MinistryId { get; set; } = "";
    [ProtoMember(2, IsRequired = true)] public PrayerPointMark Mark { get; set; } = new();
    public string ScopeId => MinistryId;
}

[ProtoContract]
public sealed class PrayerPoint
{
    [ProtoMember(1)] public string Id { get; set; } = "";
    [ProtoMember(2)] public DateTime At { get; set; }
    [ProtoMember(3)] public string Campaign { get; set; } = "";
    [ProtoMember(4)] public List<WhatHappened> Happened { get; set; } = [];
    [ProtoMember(5)] public string FirstName { get; set; } = "";
    [ProtoMember(6)] public string Point { get; set; } = "";
    [ProtoMember(7)] public string WrittenBy { get; set; } = "";
    [ProtoMember(8)] public DateTime? AnsweredAt { get; set; }
    [ProtoMember(9)] public string Answer { get; set; } = "";
    [ProtoMember(10)] public DateTime? RetiredAt { get; set; }
}

[ProtoContract]
public sealed class PrayerList
{
    [ProtoMember(1)] public List<PrayerPoint> Points { get; set; } = [];
}

using ProtoBuf;

namespace GSBC.ChurchApp.Features.Outreach.Contracts;

[ProtoContract]
public sealed class LoggedOutreach
{
    [ProtoMember(1)] public string Id { get; set; } = "";
    [ProtoMember(2)] public string Campaign { get; set; } = "";
    [ProtoMember(3)] public string On { get; set; } = "";
    [ProtoMember(4)] public int Tracts { get; set; }
    [ProtoMember(5)] public DateTime At { get; set; }
}

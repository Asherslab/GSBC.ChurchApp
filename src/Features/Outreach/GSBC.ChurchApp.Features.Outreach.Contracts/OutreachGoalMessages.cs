using GSBC.ChurchApp.Platform.Contracts.Tiers;
using ProtoBuf;

namespace GSBC.ChurchApp.Features.Outreach.Contracts;

public enum GoalCounts
{
    Nothing = 0,
    Letterboxes = 1,
    Tracts = 2,
    Conversations = 3,
}

[ProtoContract]
public sealed class Goal
{
    [ProtoMember(1)] public string Id { get; set; } = "";
    [ProtoMember(2)] public string Name { get; set; } = "";
    [ProtoMember(3)] public string Campaign { get; set; } = "";
    [ProtoMember(4)] public List<GeoPoint> Area { get; set; } = [];
    [ProtoMember(5)] public GoalCounts Counts { get; set; }
    [ProtoMember(6)] public int Target { get; set; }
    [ProtoMember(7)] public string StartsOn { get; set; } = "";
    [ProtoMember(8)] public string TargetOn { get; set; } = "";
    [ProtoMember(9)] public List<string> Regions { get; set; } = [];
    [ProtoMember(10)] public GoalStanding? Standing { get; set; }
}

[ProtoContract]
public sealed class GoalStanding
{
    [ProtoMember(1)] public int AreaLetterboxes { get; set; }
    [ProtoMember(2)] public int AreaLetterboxesDone { get; set; }
    [ProtoMember(3)] public int Counted { get; set; }
    [ProtoMember(4)] public double Share { get; set; }
    [ProtoMember(5)] public string ReachedOn { get; set; } = "";
    [ProtoMember(6)] public string OnPaceFor { get; set; } = "";
    [ProtoMember(7)] public DateTime WorkedOutAt { get; set; }
}

[ProtoContract]
public sealed class GoalSave : IScopedRequest
{
    [ProtoMember(1)] public string MinistryId { get; set; } = "";
    [ProtoMember(2, IsRequired = true)] public Goal Goal { get; set; } = new();
    public string ScopeId => MinistryId;
}

[ProtoContract]
public sealed class Boundary
{
    [ProtoMember(1)] public string Id { get; set; } = "";
    [ProtoMember(2)] public string Name { get; set; } = "";
    [ProtoMember(3)] public List<GeoPoint> Points { get; set; } = [];
}

[ProtoContract]
public sealed class BoundarySave : IScopedRequest
{
    [ProtoMember(1)] public string MinistryId { get; set; } = "";
    [ProtoMember(2, IsRequired = true)] public Boundary Boundary { get; set; } = new();
    public string ScopeId => MinistryId;
}

[ProtoContract]
public sealed class OldRecordsMark : IScopedRequest
{
    [ProtoMember(1)] public string MinistryId { get; set; } = "";
    [ProtoMember(2)] public string Id { get; set; } = "";
    [ProtoMember(3)] public string Campaign { get; set; } = "";
    [ProtoMember(4)] public string On { get; set; } = "";
    [ProtoMember(5)] public string Name { get; set; } = "";
    [ProtoMember(6)] public List<Stretch> Stretches { get; set; } = [];
    [ProtoMember(7)] public List<GeoPoint> Area { get; set; } = [];
    [ProtoMember(8)] public bool SaveArea { get; set; }
    public string ScopeId => MinistryId;
}

[ProtoContract]
public sealed class OldRecordBatch
{
    [ProtoMember(1)] public string Id { get; set; } = "";
    [ProtoMember(2)] public string Name { get; set; } = "";
    [ProtoMember(3)] public string Campaign { get; set; } = "";
    [ProtoMember(4)] public string On { get; set; } = "";
    [ProtoMember(5)] public int Stretches { get; set; }
    [ProtoMember(6)] public int Letterboxes { get; set; }
    [ProtoMember(7)] public string EnteredBy { get; set; } = "";
    [ProtoMember(8)] public DateTime EnteredAt { get; set; }
    [ProtoMember(9)] public List<GeoPoint> Area { get; set; } = [];
}

[ProtoContract]
public sealed class OldRecordBatches
{
    [ProtoMember(1)] public List<OldRecordBatch> Batches { get; set; } = [];
}

using GSBC.ChurchApp.Features.Outreach.Maps.Api.Addresses;
using GSBC.ChurchApp.Features.Outreach.Maps.Api.LandUse;
using GSBC.ChurchApp.Features.Outreach.Maps.Api.Sources;
using GSBC.ChurchApp.Features.Outreach.Maps.Api.Streets;
using GSBC.ChurchApp.Features.Outreach.Maps.Api.Tiles;
using GSBC.ChurchApp.Features.Outreach.Routing;

namespace GSBC.ChurchApp.Features.Outreach.Maps.Api.Tests;

internal sealed class FakeSources : IMapSources
{
    private readonly List<(long Id, string Name, (double X, double Y) From, (double X, double Y) To)> _streets = [];
    private readonly List<AddressPoint> _addresses = [];
    private uint _nextId = 1;

    public FakeSources()
    {
        AddStreet("Kingfisher Street", (0, 0), (300, 0));
        AddHome("Kingfisher Street", new Flat(60, 15), "12");
        AddHome("Kingfisher Street", new Flat(120, -15), "15");
    }

    public List<GeoBounds> StreetsAskedFor { get; } = [];

    public BuildHold? HoldStreets { get; set; }

    public BuildHold? HoldTiles { get; set; }

    public void AddStreet(string name, (double X, double Y) from, (double X, double Y) to) => _streets.Add((_streets.Count + 1, name, from, to));

    public void AddHome(Flat at) => AddHome("Kingfisher Street", at);

    public void AddHome(string street, Flat at, string number = "") =>
        _addresses.Add(new AddressPoint(_nextId++, Streets.Projection.ToGeo(at), street, false, "", "Albany Creek", "Brisbane City", number));

    public async Task<OsmData> StreetsAsync(GeoBounds bounds, CancellationToken cancellationToken)
    {
        StreetsAskedFor.Add(bounds);
        if (HoldStreets is { } hold)
            await hold.WaitAsync();
        Streets streets = new();
        foreach ((long id, string name, (double X, double Y) from, (double X, double Y) to) in _streets)
            streets.Way(id, "residential", name, from, to);
        return streets.Osm;
    }

    public Task<IReadOnlyList<AddressPoint>> AddressesAsync(GeoBounds bounds, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<AddressPoint>>([.. _addresses.Where(address => bounds.Contains(address.Point))]);

    public Task<LandUseMap> LandUseAsync(GeoBounds bounds, CancellationToken cancellationToken)
    {
        GeoPoint[] everywhere = [new(-28, 152), new(-28, 154), new(-27, 154), new(-27, 152)];
        Parcel residential = new([everywhere], new Dictionary<string, string> { [LandUseMap.BrisbaneZoneCode] = "LDR" });
        return Task.FromResult(new LandUseMap([], [residential]));
    }

    public byte[] Tiles { get; set; } = TileArchives.World(6);

    public Task<IRangeReader> TilesAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IRangeReader>(HoldTiles is { } hold ? new HeldReader(new BytesReader(Tiles), hold) : new BytesReader(Tiles));

    public Task<IReadOnlyList<OsmPlace>> PlacesAsync(CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<OsmPlace>>([]);

    public Task<int> CountAddressesAsync(GeoBounds bounds, CancellationToken cancellationToken) =>
        Task.FromResult(_addresses.Count(address => bounds.Contains(address.Point)));
}

internal sealed class BuildHold
{
    private readonly TaskCompletionSource _released = new(TaskCreationOptions.RunContinuationsAsynchronously);

    public TaskCompletionSource Reached { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

    public async Task WaitAsync()
    {
        Reached.TrySetResult();
        await _released.Task;
    }

    public void Release() => _released.TrySetResult();
}

internal sealed class HeldReader(IRangeReader inner, BuildHold hold) : IRangeReader
{
    public async Task<byte[]> ReadAsync(long offset, long length, CancellationToken cancellationToken)
    {
        await hold.WaitAsync();
        return await inner.ReadAsync(offset, length, cancellationToken);
    }
}

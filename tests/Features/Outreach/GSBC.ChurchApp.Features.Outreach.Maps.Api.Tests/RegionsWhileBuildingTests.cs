using GSBC.ChurchApp.Features.Outreach.Maps.Api.Data;
using GSBC.ChurchApp.Features.Outreach.Maps.Contracts;
using GSBC.ChurchApp.Features.Outreach.Routing;
using GSBC.ChurchApp.Testing;
using Microsoft.EntityFrameworkCore;

namespace GSBC.ChurchApp.Features.Outreach.Maps.Api.Tests;

[Integration("Regions are switched off, on and added while the area builds: one waiting is dropped, one being built is never published, one rebuilt stays deleted, one added builds next, an area deleted mid-build goes, and nothing is left in the media bucket")]
public sealed class RegionsWhileBuildingTests : IAsyncLifetime
{
    private static readonly CellRef Home = new() { Row = 0, Column = 0 };
    private static readonly CellRef East = new() { Row = 0, Column = 1 };
    private static readonly CellRef West = new() { Row = 0, Column = -1 };

    private MapsHost _host = null!;
    private MapArea _area = null!;

    public async ValueTask InitializeAsync()
    {
        _host = await MapsHost.StartAsync();
        _host.Sources.AddStreet("Heron Street", (3000, 0), (3300, 0));
        _host.Sources.AddHome("Heron Street", new Flat(3100, 15));
        _host.Sources.AddStreet("Wren Street", (-3300, 0), (-3000, 0));
        _host.Sources.AddHome("Wren Street", new Flat(-3100, 15));
        GeoPoint centre = Streets.Point(0, 0);
        _area = await _host.WithServiceAsync(maps => maps.AddAsync(new AddMapArea { Name = "Test area", CentreLatitude = centre.Lat, CentreLongitude = centre.Lon, RadiusKm = 1.5 }));
        await _host.BuildAsync(_area.Id);
    }

    public async ValueTask DisposeAsync() => await _host.DisposeAsync();

    [Fact]
    public async Task ARegionSwitchedOffWhileWaitingToBuildIsDroppedFromTheBuild()
    {
        string east = RegionId(await ChangeAsync(on: [East]), East);
        BuildHold hold = _host.Sources.HoldStreets = new BuildHold();

        Task build = _host.BuildAsync(_area.Id);
        await hold.Reached.Task;
        await ChangeAsync(off: [East]);
        hold.Release();
        await build;

        Assert.DoesNotContain(await _host.AllRegionsAsync(), region => region.Id == east);
        Assert.False(await HasAddressesAsync(east));
        Assert.Empty(await _host.FilesNotInUseAsync());
        MapArea area = await AreaAsync();
        Assert.Equal(MapAreaStates.Built, area.State);
        Assert.All(area.Cells, cell => Assert.False(cell.Pending));
    }

    [Fact]
    public async Task ARegionSwitchedOffWhileItsMapIsCutIsNeverPublishedAndOneAddedBuildsNext()
    {
        string east = RegionId(await ChangeAsync(on: [East]), East);
        BuildHold hold = _host.Sources.HoldTiles = new BuildHold();

        Task build = _host.BuildAsync(_area.Id);
        await hold.Reached.Task;
        await ChangeAsync(off: [East]);
        string west = RegionId(await ChangeAsync(on: [West]), West);
        hold.Release();
        await build;

        Assert.DoesNotContain(await _host.AllRegionsAsync(), region => region.Id == east);
        Assert.Null(await _host.LatestFeedRowAsync(east));
        Assert.False(await HasAddressesAsync(east));
        Assert.Empty(await _host.FilesNotInUseAsync());
        Assert.Equal(MapAreaStates.Waiting, (await AreaAsync()).State);

        _host.Sources.HoldTiles = null;
        await _host.BuildAsync(_area.Id);

        Assert.Equal([RegionId(_area, Home), west], (await _host.RegionsAsync(_area.Id)).Select(region => region.Id).Order());
        Assert.Equal(MapAreaStates.Built, (await AreaAsync()).State);
    }

    [Fact]
    public async Task ARegionSwitchedOffWhileTheAreaRebuildsStaysDeleted()
    {
        string eastId = RegionId(await ChangeAsync(on: [East]), East);
        await _host.BuildAsync(_area.Id);
        RegionRecord east = (await _host.AllRegionsAsync()).Single(region => region.Id == eastId);
        await _host.WithServiceAsync(maps => maps.RebuildAsync(new MapAreaRef { Id = _area.Id }));
        BuildHold hold = _host.Sources.HoldStreets = new BuildHold();

        Task build = _host.BuildAsync(_area.Id);
        await hold.Reached.Task;
        await ChangeAsync(off: [East]);
        hold.Release();
        await build;

        Assert.DoesNotContain(await _host.AllRegionsAsync(), region => region.Id == east.Id);
        Assert.True((await _host.LatestFeedRowAsync(east.Id))!.Deleted);
        Assert.Null(await _host.FindAsync(east.StreetsKey));
        Assert.Null(await _host.FindAsync(east.MapKey));
        Assert.False(await HasAddressesAsync(east.Id));
        Assert.Empty(await _host.FilesNotInUseAsync());
        Assert.Equal(MapAreaStates.Built, (await AreaAsync()).State);
    }

    [Fact]
    public async Task AnAreaDeletedWhileItBuildsLeavesNothingBehind()
    {
        await ChangeAsync(on: [East]);
        BuildHold hold = _host.Sources.HoldTiles = new BuildHold();

        Task build = _host.BuildAsync(_area.Id);
        await hold.Reached.Task;
        await _host.WithServiceAsync(maps => maps.DeleteAsync(new MapAreaRef { Id = _area.Id }));
        hold.Release();
        await build;

        Assert.Empty(await _host.AllRegionsAsync());
        Assert.False(await _host.WithDbAsync(db => db.Addresses.AnyAsync()));
        Assert.Empty(await _host.FilesNotInUseAsync());
    }

    private static string RegionId(MapArea area, CellRef at) => area.Cells.Single(cell => cell.Ref.Equals(at)).RegionId;

    private Task<bool> HasAddressesAsync(string regionId) => _host.WithDbAsync(db => db.Addresses.AnyAsync(address => address.RegionId == regionId));

    private async Task<MapArea> AreaAsync() =>
        (await _host.WithServiceAsync(maps => maps.AreasAsync(new MapAreaListRequest()))).Areas.Single(area => area.Id == _area.Id);

    private Task<MapArea> ChangeAsync(List<CellRef>? on = null, List<CellRef>? off = null) =>
        _host.WithServiceAsync(maps => maps.ChangeRegionsAsync(new RegionChange { AreaId = _area.Id, On = on ?? [], Off = off ?? [] }));
}

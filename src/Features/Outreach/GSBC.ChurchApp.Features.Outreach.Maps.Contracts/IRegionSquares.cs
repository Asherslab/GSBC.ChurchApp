namespace GSBC.ChurchApp.Features.Outreach.Maps.Contracts;

public interface IRegionSquares
{
    Task<IReadOnlyList<RegionSquare>> BuiltAsync(CancellationToken cancellationToken);

    Task<byte[]?> StreetsAsync(string regionId, CancellationToken cancellationToken);
}

public sealed record RegionSquare(string RegionId, double South, double West, double North, double East);

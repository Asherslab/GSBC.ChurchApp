namespace GSBC.ChurchApp.Platform.Ui.Maps;

public sealed record MapSavedLine(string Id, string Name, IReadOnlyList<MapPoint> Points);

public sealed record MapCutResult(IReadOnlyList<MapPoint> Area, IReadOnlyList<MapPoint> Line, string? SavedLineId);

public sealed class MapCutting
{
    private IReadOnlyList<MapPoint> _drawn = [];

    public MapCutting(IReadOnlyList<MapPoint> area, IReadOnlyList<MapSavedLine> savedLines)
    {
        Area = area;
        SavedLines = [.. savedLines.Where(line => line.Points.Count >= 2 && MapCut.Along(area, line.Points).Cuts)];
    }

    public IReadOnlyList<MapPoint> Area { get; }

    public IReadOnlyList<MapSavedLine> SavedLines { get; }

    public int Placed { get; private set; }

    public MapCutPieces? Pieces { get; private set; }

    public string? SavedLineId { get; private set; }

    public int? Lit { get; private set; }

    public bool ChoosingSide => Pieces is not null;

    internal IReadOnlyList<MapPoint> Drawn => _drawn;

    internal int Version { get; private set; }

    public event Action? Changed;

    public string Text => Pieces switch
    {
        null when Placed == 0 && SavedLines.Count > 0 => "Cut along a line: click along it, or click a saved line",
        null when Placed == 0 => "Cut along a line: click along it, from one side of the area to the other",
        null => "Click along the line; double-click or Finish line to end it",
        { Cuts: false } => "The line doesn't cross the area. Go back and draw it from one side to the other",
        _ => "Choose the side to keep",
    };

    public void BackToLine()
    {
        Pieces = null;
        Lit = null;
        Placed = SavedLineId is null ? _drawn.Count : 0;
        if (SavedLineId is not null)
            _drawn = [];
        SavedLineId = null;
        Version++;
        Changed?.Invoke();
    }

    public event Action<MapCutResult>? Chosen;

    public event Action? Cancelled;

    public void Cancel() => Cancelled?.Invoke();

    public void Choose(int piece)
    {
        if (Pieces is { Cuts: true } pieces && piece >= 0 && piece < pieces.Pieces.Count)
            Chosen?.Invoke(new MapCutResult(pieces.Pieces[piece], pieces.Line, SavedLineId));
    }

    public void Light(int? piece)
    {
        if (Lit == piece)
            return;
        Lit = piece;
        Changed?.Invoke();
    }

    internal void Placing(int count)
    {
        Placed = count;
        Changed?.Invoke();
    }

    public void Draw(IReadOnlyList<MapPoint> line)
    {
        _drawn = line;
        SavedLineId = null;
        Cut(line);
    }

    public void Pick(string id)
    {
        if (SavedLines.FirstOrDefault(line => line.Id == id) is not { } saved)
            return;
        _drawn = [];
        SavedLineId = saved.Id;
        Cut(saved.Points);
    }

    internal static MapCutting Sample()
    {
        MapCutting sample = new([new(0, 0), new(0, 4), new(3, 4), new(3, 0)], []);
        sample.Draw([new(1, 1), new(2, 3)]);
        sample.Light(1);
        return sample;
    }

    private void Cut(IReadOnlyList<MapPoint> line)
    {
        Pieces = MapCut.Along(Area, line);
        Lit = null;
        Version++;
        Changed?.Invoke();
    }
}

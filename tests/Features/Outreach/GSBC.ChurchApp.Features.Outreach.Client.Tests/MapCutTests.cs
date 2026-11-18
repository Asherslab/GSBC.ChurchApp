using GSBC.ChurchApp.Platform.Ui.Maps;

namespace GSBC.ChurchApp.Features.Outreach.Client.Tests;

public sealed class MapCutTests
{
    private static readonly IReadOnlyList<MapPoint> Square = [P(0, 0), P(0, 4), P(4, 4), P(4, 0)];

    [Fact]
    public void ALineRightAcrossKeepsTheSideClicked()
    {
        MapCutPieces cut = MapCut.Along(Square, [P(1, -1), P(2, 2), P(1, 5)]);

        Assert.Equal(2, cut.Pieces.Count);
        Assert.Equal(16, cut.Pieces.Sum(MapCut.Size), 9);
        IReadOnlyList<MapPoint> south = Assert.IsAssignableFrom<IReadOnlyList<MapPoint>>(cut.PieceAt(P(0.5, 1)));
        Assert.Equal(20.0 / 3, MapCut.Size(south), 9);
        Assert.Contains(P(2, 2), south);
        Assert.False(MapCut.Contains(south, P(3, 3)));
    }

    [Fact]
    public void ALineThatStopsShortIsCarriedOnStraightToTheEdge()
    {
        MapCutPieces cut = MapCut.Along(Square, [P(2, 1), P(2, 3)]);

        Assert.Equal(P(2, 0), cut.Line[0]);
        Assert.Equal(P(2, 4), cut.Line[^1]);
        Assert.Equal([8.0, 8.0], cut.Pieces.Select(MapCut.Size).Order().Select(size => Math.Round(size, 9)));
    }

    [Fact]
    public void AWindingLineCanMakeMoreThanTwoPieces()
    {
        MapCutPieces cut = MapCut.Along(Square, [P(1, -1), P(1, 5), P(3, 5), P(3, -1)]);

        Assert.Equal(3, cut.Pieces.Count);
        Assert.Equal(16, cut.Pieces.Sum(MapCut.Size), 9);
        Assert.Equal(8, MapCut.Size(cut.PieceAt(P(2, 2))!), 9);
    }

    [Fact]
    public void ALineOutsideTheAreaLeavesItWhole()
    {
        MapCutPieces cut = MapCut.Along([.. Square, Square[0]], [P(5, -1), P(5, 5)]);

        Assert.False(cut.Cuts);
        Assert.Equal(16, MapCut.Size(Assert.Single(cut.Pieces)), 9);
    }

    [Fact]
    public void AKeepButtonSitsInsideAHorseshoeShapedPiece()
    {
        IReadOnlyList<MapPoint> u = [P(0, 0), P(4, 0), P(4, 1), P(1, 1), P(1, 3), P(4, 3), P(4, 4), P(0, 4)];

        Assert.True(MapCut.Contains(u, MapCut.Middle(u)));
    }

    [Fact]
    public void OnlySavedLinesThatCrossTheAreaAreOffered()
    {
        MapCutting cutting = new(Square, [new("river", "River", [P(2, -1), P(2, 5)]), new("far", "Far road", [P(9, -1), P(9, 5)])]);

        Assert.Equal("river", Assert.Single(cutting.SavedLines).Id);
    }

    [Fact]
    public void KeepingASideOfASavedLineSaysWhichLineCutIt()
    {
        MapCutting cutting = new(Square, [new("river", "River", [P(2, -1), P(2, 5)])]);
        MapCutResult? kept = null;
        cutting.Chosen += result => kept = result;

        cutting.Pick("river");
        cutting.Choose(cutting.Pieces!.Pieces.ToList().IndexOf(cutting.Pieces.PieceAt(P(3, 2))!));

        Assert.Equal("river", kept?.SavedLineId);
        Assert.Equal(8, MapCut.Size(kept!.Area), 9);
        Assert.True(MapCut.Contains(kept.Area, P(3, 2)));
    }

    [Fact]
    public void GoingBackToTheLineKeepsThePointsDrawn()
    {
        MapCutting cutting = new(Square, []);
        cutting.Draw([P(1, -1), P(3, 5)]);

        cutting.BackToLine();

        Assert.False(cutting.ChoosingSide);
        Assert.Equal(2, cutting.Placed);
    }

    private static MapPoint P(double lat, double lon) => new(lat, lon);
}

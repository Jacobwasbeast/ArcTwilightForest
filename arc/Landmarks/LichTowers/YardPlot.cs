using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.LichTowers;

internal sealed class YardPlot : LandmarkPiece
{
    internal YardPlot(BoundingBox box, Direction facing) : base(box, facing)
    {
    }

    internal override int SpawnList => PartRole.YardSpawns;

    internal override void Build(PieceCanvas canvas)
    {
    }
}

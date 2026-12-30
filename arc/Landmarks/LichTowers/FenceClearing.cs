using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.LichTowers;

internal sealed class FenceClearing : LandmarkPiece
{
    internal FenceClearing(BoundingBox box, Direction facing) : base(box, facing)
    {
    }

    internal override int SpawnList => PartRole.NoSpawns;

    internal override void Build(PieceCanvas canvas)
    {
    }
}

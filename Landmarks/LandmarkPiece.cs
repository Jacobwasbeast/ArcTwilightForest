using ArcTwilightForest.Landmarks.Shaping;
using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks;

internal abstract class LandmarkPiece
{
    protected LandmarkPiece(BoundingBox box, Direction facing)
    {
        Box = box;
        Facing = facing;
    }

    internal BoundingBox Box { get; }
    internal Direction Facing { get; }
    internal virtual BeardKind Beard => BeardKind.None;
    internal virtual int GroundDelta => 0;
    internal virtual int SpawnList => 0;
    internal virtual int Order => 0;
    internal virtual bool IsOpenToGrowth => false;
    internal virtual int GrowthGap => 0;
    internal virtual bool IsGuarded => true;

    internal abstract void Build(PieceCanvas canvas);
}

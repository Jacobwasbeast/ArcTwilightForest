using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.Strongholds;

internal sealed class Hallway : StrongholdPiece
{
    internal Hallway(int depth, Direction facing, BlockPos entry)
        : base(depth, Frame(entry, facing, 4, 1, 9, 7, 18), facing)
    {
    }

    internal override void Grow(StrongholdGrowth growth)
    {
        AddDoor(4, 1, 0);
        growth.Extend(this, Rotation.None, 4, 1, 18);
    }

    internal override void Build(PieceCanvas canvas)
    {
        StrongholdWalls.Build(canvas, 8, 6, 17);
        StrongholdDecor.BuildWallStatue(canvas, 1, 1, 9, Direction.East);
        StrongholdDecor.BuildWallStatue(canvas, 7, 1, 9, Direction.West);
        BuildDoors(canvas);
    }
}

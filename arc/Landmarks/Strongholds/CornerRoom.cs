using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.Strongholds;

internal sealed class CornerRoom : StrongholdPiece
{
    private readonly bool _isLeft;

    internal CornerRoom(int depth, Direction facing, BlockPos entry, bool isLeft)
        : base(depth, Frame(entry, facing, 4, 1, 9, 7, 9), facing) => _isLeft = isLeft;

    internal override void Grow(StrongholdGrowth growth)
    {
        AddDoor(4, 1, 0);
        if (_isLeft)
            growth.Extend(this, Rotation.Counterclockwise90, 9, 1, 4);
        else
            growth.Extend(this, Rotation.Clockwise90, -1, 1, 4);
    }

    internal override void Build(PieceCanvas canvas)
    {
        StrongholdWalls.Build(canvas, 8, 6, 8);
        if (_isLeft)
            StrongholdDecor.BuildCornerStatue(canvas, 2, 1, 6, Direction.East, Direction.North);
        else
            StrongholdDecor.BuildCornerStatue(canvas, 6, 1, 6, Direction.West, Direction.North);
        BuildDoors(canvas);
    }
}

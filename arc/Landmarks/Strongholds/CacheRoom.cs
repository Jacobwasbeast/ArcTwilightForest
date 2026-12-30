using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.Strongholds;

internal sealed class CacheRoom : StrongholdPiece
{
    private const int TrapRarity = 3;

    private bool _isTrapped;

    internal CacheRoom(int depth, Direction facing, BlockPos entry)
        : base(depth, Frame(entry, facing, 4, 1, 9, 7, 9), facing)
    {
    }

    internal override void Grow(StrongholdGrowth growth)
    {
        AddDoor(4, 1, 0);
        _isTrapped = growth.Random.NextInt(TrapRarity) == 0;
    }

    internal override void Build(PieceCanvas canvas)
    {
        StrongholdWalls.Build(canvas, 8, 6, 8);
        StrongholdDecor.BuildWallStatue(canvas, 1, 1, 4, Direction.East);
        StrongholdDecor.BuildWallStatue(canvas, 7, 1, 4, Direction.West);
        StrongholdDecor.BuildWallStatue(canvas, 4, 1, 7, Direction.North);
        BuildDoors(canvas);
        StrongholdDecor.BuildCache(canvas, 4, 3, _isTrapped);
    }
}

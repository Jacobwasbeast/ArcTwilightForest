using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.Strongholds;

internal sealed class TreasureHallway : StrongholdPiece
{
    internal TreasureHallway(int depth, Direction facing, BlockPos entry)
        : base(depth, Frame(entry, facing, 4, 1, 9, 7, 27), facing)
    {
    }

    internal override void Grow(StrongholdGrowth growth)
    {
        AddDoor(4, 1, 0);
        growth.Extend(this, Rotation.None, 4, 1, 27);
    }

    internal override void Build(PieceCanvas canvas)
    {
        StrongholdWalls.Build(canvas, 8, 6, 26);
        StrongholdDecor.BuildWallStatue(canvas, 1, 1, 9, Direction.East);
        StrongholdDecor.BuildWallStatue(canvas, 1, 1, 17, Direction.East);
        StrongholdDecor.BuildWallStatue(canvas, 7, 1, 9, Direction.West);
        StrongholdDecor.BuildWallStatue(canvas, 7, 1, 17, Direction.West);
        BuildAlcove(canvas.Turn(((Box.X0 ^ Box.Z0) & 1) == 0 ? Rotation.None : Rotation.Clockwise180));
        BuildDoors(canvas);
    }

    private static void BuildAlcove(PieceCanvas canvas)
    {
        canvas.SetChest(StrongholdDecor.CacheLoot, 8, 2, 13, canvas.Turn(Direction.East));
        canvas.Set(StrongholdBlocks.MakeStair(Direction.South, true), 8, 3, 12);
        canvas.Set(StrongholdBlocks.MakeStair(Direction.West, true), 8, 3, 13);
        canvas.Set(StrongholdBlocks.MakeStair(Direction.North, true), 8, 3, 14);
        canvas.Set(StrongholdBlocks.Fence, 8, 2, 12);
        canvas.Set(StrongholdBlocks.Fence, 8, 2, 14);
        canvas.Set(StrongholdBlocks.MakeStair(Direction.South), 7, 1, 12);
        canvas.Set(StrongholdBlocks.MakeStair(Direction.West), 7, 1, 13);
        canvas.Set(StrongholdBlocks.MakeStair(Direction.North), 7, 1, 14);
    }
}

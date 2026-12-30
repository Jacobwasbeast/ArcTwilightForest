using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Landmarks.Strongholds;

internal sealed class CrossingRoom : StrongholdPiece
{
    internal CrossingRoom(int depth, Direction facing, BlockPos entry)
        : base(depth, Frame(entry, facing, 13, 1, 18, 7, 18), facing)
    {
    }

    internal override void Grow(StrongholdGrowth growth)
    {
        AddDoor(13, 1, 0);
        growth.Extend(this, Rotation.None, 4, 1, 18);
        growth.Extend(this, Rotation.Clockwise90, -1, 1, 13);
        growth.Extend(this, Rotation.Counterclockwise90, 18, 1, 4);
    }

    internal override void Build(PieceCanvas canvas)
    {
        StrongholdWalls.Build(canvas, 17, 6, 17);
        StrongholdDecor.BuildCornerStatue(canvas, 2, 1, 2, Direction.East, Direction.South);
        StrongholdDecor.BuildCornerStatue(canvas, 15, 1, 15, Direction.West, Direction.North);
        canvas.Fill(StrongholdBlocks.Pillar, 8, 1, 8, 9, 5, 9);
        StrongholdDecor.BuildWallStatue(canvas, 8, 1, 7, Direction.North);
        StrongholdDecor.BuildWallStatue(canvas, 7, 1, 9, Direction.West);
        StrongholdDecor.BuildWallStatue(canvas, 9, 1, 10, Direction.South);
        StrongholdDecor.BuildWallStatue(canvas, 10, 1, 8, Direction.East);
        foreach (Rotation turn in Rotation.Values)
            BuildTable(canvas.Turn(turn));
        BuildDoors(canvas);
    }

    private static void BuildTable(PieceCanvas canvas)
    {
        canvas.Set(StrongholdBlocks.MakeStair(GameBlocks.OakStairs, Direction.West, true), 5, 1, 3);
        canvas.Set(StrongholdBlocks.MakeStair(GameBlocks.OakStairs, Direction.South, true), 5, 1, 4);
        canvas.Set(StrongholdBlocks.MakeStair(GameBlocks.OakStairs, Direction.North, true), 6, 1, 3);
        canvas.Set(StrongholdBlocks.MakeStair(GameBlocks.OakStairs, Direction.East, true), 6, 1, 4);
        canvas.Set(StrongholdBlocks.MakeStair(GameBlocks.SpruceStairs, Direction.South), 5, 1, 2);
        canvas.Set(StrongholdBlocks.MakeStair(GameBlocks.SpruceStairs, Direction.West), 7, 1, 3);
        canvas.Set(StrongholdBlocks.MakeStair(GameBlocks.SpruceStairs, Direction.North), 6, 1, 5);
        canvas.Set(StrongholdBlocks.MakeStair(GameBlocks.SpruceStairs, Direction.East), 4, 1, 4);
    }
}

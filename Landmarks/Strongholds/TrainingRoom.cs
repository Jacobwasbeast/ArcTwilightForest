using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Landmarks.Strongholds;

internal sealed class TrainingRoom : StrongholdPiece
{
    private const float SandShare = 0.7f;

    internal TrainingRoom(int depth, Direction facing, BlockPos entry)
        : base(depth, Frame(entry, facing, 13, 1, 18, 7, 18), facing)
    {
    }

    internal override void Grow(StrongholdGrowth growth)
    {
        AddDoor(13, 1, 0);
        growth.Extend(this, Rotation.None, 4, 1, 18);
    }

    internal override void Build(PieceCanvas canvas)
    {
        StrongholdWalls.Build(canvas, 17, 6, 17);
        StrongholdDecor.BuildCornerStatue(canvas, 2, 1, 2, Direction.East, Direction.South);
        StrongholdDecor.BuildCornerStatue(canvas, 15, 1, 15, Direction.West, Direction.North);
        ScatterSand(canvas, 4, 4);
        ScatterSand(canvas, 9, 4);
        ScatterSand(canvas, 9, 9);
        BuildDummy(canvas);
        BuildDummy(canvas.Turn(Rotation.Clockwise90));
        BuildDummy(canvas.Turn(Rotation.Clockwise180));
        BuildSmithy(canvas);
        BuildDoors(canvas);
    }

    private static void ScatterSand(PieceCanvas canvas, int x, int z)
    {
        BlockState sand = GameBlocks.Sand.DefaultBlockState;
        canvas.Shell(sand, sand, x, 0, z, x + 4, 0, z + 4, false, SandShare);
    }

    private static void BuildDummy(PieceCanvas canvas)
    {
        canvas.Fill(GameBlocks.Sand.DefaultBlockState, 5, 0, 5, 7, 0, 7);
        canvas.Set(StrongholdBlocks.Fence, 6, 1, 6);
        canvas.Set(GameBlocks.OakFence.DefaultBlockState, 5, 2, 6);
        canvas.Set(GameBlocks.OakFence.DefaultBlockState, 7, 2, 6);
        canvas.Set(GameBlocks.BirchPlanks.DefaultBlockState, 6, 2, 6);
        canvas.Set(GameBlocks.CarvedPumpkin.DefaultBlockState.SetValue(HorizontalDirectionalBlock.FacingProperty,
            Direction.North), 6, 3, 6);
    }

    private static void BuildSmithy(PieceCanvas canvas)
    {
        canvas.Fill(GameBlocks.Cobblestone.DefaultBlockState, 5, 0, 10, 7, 0, 12);
        canvas.Fill(StrongholdBlocks.Pillar, 5, 1, 12, 5, 2, 12);
        canvas.Set(StrongholdBlocks.Pillar, 6, 1, 12);
        canvas.Set(StrongholdBlocks.Pillar, 5, 1, 11);
        canvas.Set(StrongholdBlocks.MakeStair(Direction.East), 6, 2, 12);
        canvas.Set(StrongholdBlocks.MakeStair(Direction.East), 7, 1, 12);
        canvas.Set(StrongholdBlocks.MakeStair(Direction.North), 5, 2, 11);
        canvas.Set(StrongholdBlocks.MakeStair(Direction.North), 5, 1, 10);
        canvas.Set(GameBlocks.Anvil.DefaultBlockState, 6, 1, 11);
    }
}

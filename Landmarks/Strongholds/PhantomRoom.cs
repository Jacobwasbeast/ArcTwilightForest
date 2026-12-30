using ArcTwilightForest.Mobs.Bosses;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Landmarks.Strongholds;

internal sealed class PhantomRoom : StrongholdPiece
{
    private const int TorchRarity = 7;

    internal PhantomRoom(int depth, Direction facing, BlockPos entry)
        : base(depth, Frame(entry, facing, 13, 1, 27, 7, 27), facing)
    {
    }

    internal override int SpawnList => int.MaxValue;

    internal override void Grow(StrongholdGrowth growth) => AddDoor(13, 1, 0);

    internal override void Build(PieceCanvas canvas)
    {
        StrongholdWalls.Build(canvas, 26, 6, 26);
        BlockState obsidian = GameBlocks.Obsidian.DefaultBlockState;
        canvas.Fill(StrongholdBlocks.PickWall, 3, 1, 3, 23, 5, 23);
        canvas.Clear(4, 1, 4, 22, 5, 22);
        canvas.Fill(obsidian, 1, 1, 1, 2, 5, 25);
        canvas.Fill(obsidian, 24, 1, 1, 25, 5, 25);
        canvas.Fill(StrongholdBlocks.PickWall, 3, 1, 1, 3, 5, 3);
        canvas.Fill(StrongholdBlocks.PickWall, 3, 1, 23, 3, 5, 25);
        canvas.Fill(StrongholdBlocks.PickWall, 23, 1, 1, 23, 5, 3);
        canvas.Fill(StrongholdBlocks.PickWall, 23, 1, 23, 23, 5, 25);
        canvas.Fill(obsidian, 4, 1, 1, 22, 5, 2);
        canvas.Fill(obsidian, 4, 1, 24, 22, 5, 25);
        foreach (Rotation turn in Rotation.Values)
            BuildCorner(canvas.Turn(turn));
        for (int x = 8; x <= 18; x += 5)
        {
            BuildSarcophagus(canvas, x, 8);
            BuildSarcophagus(canvas, x, 15);
        }

        canvas.Clear(12, 1, 1, 14, 4, 2);
        canvas.Fill(StrongholdBlocks.Bars, 12, 1, 3, 14, 4, 3);
        canvas.Set(TwilightBosses.KnightPhantom.Spawner.DefaultBlockState, 13, 2, 13);
        BuildDoors(canvas);
    }

    private static void BuildCorner(PieceCanvas canvas)
    {
        canvas.Fill(StrongholdBlocks.PickWall, 4, 1, 4, 4, 5, 7);
        canvas.Fill(StrongholdBlocks.PickWall, 5, 1, 4, 5, 5, 5);
        canvas.Fill(StrongholdBlocks.PickWall, 6, 1, 4, 7, 5, 4);
        StrongholdDecor.AddBraces(canvas, 4, 7, Direction.South, 5);
        StrongholdDecor.AddBraces(canvas, 7, 4, Direction.East, 5);
        StrongholdDecor.AddBraces(canvas, 5, 5, Direction.South, 5);
        StrongholdDecor.AddBraces(canvas, 5, 5, Direction.East, 5);
        StrongholdDecor.AddBraces(canvas, 5, 6, Direction.East, 5);
    }

    private static void BuildSarcophagus(PieceCanvas canvas, int x, int z)
    {
        BuildPost(canvas, x - 1, z);
        BuildPost(canvas, x + 1, z);
        BuildPost(canvas, x - 1, z + 3);
        BuildPost(canvas, x + 1, z + 3);
        canvas.Set(StrongholdBlocks.MakeStair(Direction.North), x, 1, z);
        canvas.Set(StrongholdBlocks.MakeStair(Direction.South), x, 1, z + 3);
        canvas.Fill(StrongholdBlocks.MakeStair(Direction.East), x + 1, 1, z + 1, x + 1, 1, z + 2);
        canvas.Fill(StrongholdBlocks.MakeStair(Direction.West), x - 1, 1, z + 1, x - 1, 1, z + 2);
        canvas.Fill(GameBlocks.SmoothStoneSlab.DefaultBlockState, x, 2, z + 1, x, 2, z + 2);
    }

    private static void BuildPost(PieceCanvas canvas, int x, int z)
    {
        canvas.Set(StrongholdBlocks.Pillar, x, 1, z);
        canvas.Set(canvas.Random.NextInt(TorchRarity) == 0
            ? GameBlocks.Torch.DefaultBlockState
            : StrongholdBlocks.Fence, x, 2, z);
    }
}

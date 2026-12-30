using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.Labyrinths;

internal static class Overgrowth
{
    private const int Ceiling = 6;
    private const int TallestStem = 4;

    internal static void HangRoots(PieceCanvas canvas, int x, int z, int depth)
    {
        Random random = canvas.Random;
        if (random.NextInt(depth + 2) == 0)
            return;
        int length = random.NextInt(Ceiling);
        canvas.Set(GameBlocks.Dirt.DefaultBlockState, x, Ceiling, z);
        for (int y = Ceiling - length; y < Ceiling; ++y)
            canvas.Set(LabyrinthBlocks.RootStrand, x, y, z);
        for (int y = 1; y <= 2 && random.NextInt(depth + 1) > 1; ++y)
            canvas.Set(GameBlocks.Gravel.DefaultBlockState, x, y, z);
    }

    internal static BlockState PickMushroom(Random random) => random.NextBoolean()
        ? GameBlocks.RedMushroom.DefaultBlockState
        : GameBlocks.BrownMushroom.DefaultBlockState;

    internal static BlockState GetCap(bool isRed) => isRed
        ? GameBlocks.RedMushroomBlock.DefaultBlockState
        : GameBlocks.BrownMushroomBlock.DefaultBlockState;

    internal static BlockState GetStem() => GameBlocks.MushroomStem.DefaultBlockState
        .SetValue(HugeMushroomBlock.UP, false).SetValue(HugeMushroomBlock.Down, false);

    internal static void GrowAgainstWall(PieceCanvas canvas, BlockState cap, int x, int innerX, int deepest)
    {
        int y = canvas.Random.NextInt(TallestStem) + 1;
        int z = canvas.Random.NextInt(deepest) + 1;
        canvas.Fill(GetStem(), x, 1, z, x, y, z);
        canvas.Fill(cap, System.Math.Min(x, innerX), y, z - 1, System.Math.Max(x, innerX), y, z + 1);
    }

    internal static void SpreadMycelium(PieceCanvas canvas, int x, int z, int chance)
    {
        if (canvas.Random.NextInt(chance) > 0)
            canvas.Set(GameBlocks.Mycelium.DefaultBlockState, x, 0, z);
    }
}

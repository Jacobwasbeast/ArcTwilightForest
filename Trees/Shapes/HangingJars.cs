using ArcTwilightForest.Jars;
using ArcTwilightForest.Ropes;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Trees.Shapes;

internal static class HangingJars
{
    private const int Shortest = 5;
    private const int ExtraLengths = 16;
    private const int LeastRoom = 2;
    private const int ChainOdds = 4;
    private const int CicadaOdds = 11;

    internal static void Place(TreePlacer tree, int most)
    {
        int count = 1 + tree.Random.NextInt(most);
        for (int i = 0; i < count && tree.Leaves.Count > 0; ++i)
        {
            BlockPos leaf = tree.Leaves[tree.Random.NextInt(tree.Leaves.Count)];
            int length = Measure(tree, leaf, Shortest + tree.Random.NextInt(ExtraLengths));
            if (length <= LeastRoom)
                continue;
            BlockState cord = tree.Random.NextInt(ChainOdds) == 0
                ? GameBlocks.Chain.DefaultBlockState
                : TwilightRopes.Rope.Stretch(Direction.Down);
            for (int y = 1; y < length; ++y)
                PlaceInAir(tree, leaf.Below(y), cord);
            JarBlock jar = tree.Random.NextInt(CicadaOdds) == 0 ? TwilightJars.CicadaJar : TwilightJars.FireflyJar;
            PlaceInAir(tree, leaf.Below(length), jar.DefaultBlockState);
        }
    }

    private static int Measure(TreePlacer tree, BlockPos leaf, int length)
    {
        bool isPastLeaves = false;
        for (int y = 1; y <= length; ++y)
        {
            bool isAir = tree.Level.IsEmptyBlock(leaf.Below(y));
            if (isPastLeaves && !isAir)
                return y - 1;
            isPastLeaves |= isAir;
        }

        return length;
    }

    private static void PlaceInAir(TreePlacer tree, BlockPos pos, BlockState state)
    {
        if (tree.Level.IsEmptyBlock(pos))
            tree.Place(pos, state);
    }
}

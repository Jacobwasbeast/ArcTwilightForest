using System.Collections.Generic;
using ArcTwilightForest.Critters;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Trees.Shapes;

internal static class TrunkBugs
{
    private const int Fewest = 5;
    private const int FirefliesPerRadius = 6;
    private const int CicadasPerRadius = 3;
    private const double HighestPart = 0.9;

    internal static void PlaceFireflies(TreePlacer tree, int count)
    {
        IReadOnlyList<BlockPos> wood = tree.Trunk;
        for (int i = 0; i < count && wood.Count > 0; ++i)
        {
            Direction side = DirectionPlane.Horizontal.GetRandomDirection(tree.Random);
            BlockPos pos = wood[tree.Random.NextInt(wood.Count)].Relative(side);
            if (tree.Level.IsEmptyBlock(pos))
                tree.Place(pos, Resting(TwilightCritters.Firefly, side));
        }
    }

    internal static void PlaceAround(TreePlacer tree, BlockPos foot, int height, int radius)
    {
        PlaceSwarm(tree, foot, height, radius, TwilightCritters.Firefly, FirefliesPerRadius);
        PlaceSwarm(tree, foot, height, radius, TwilightCritters.Cicada, CicadasPerRadius);
    }

    private static void PlaceSwarm(TreePlacer tree, BlockPos foot, int height, int radius, Block bug, int perRadius)
    {
        Random random = tree.Random;
        int count = Fewest + random.NextInt(perRadius * radius);
        for (int i = 0; i <= count; ++i)
        {
            int rise = (int)(height * random.NextDouble() * HighestPart) + height / 10;
            double turn = random.NextDouble();
            BlockPos pos = TreeAngle.Translate(foot.Above(rise), radius + 1, turn, TreeAngle.Level);
            Direction facing = TreeAngle.Facing(turn);
            if (tree.Level.IsEmptyBlock(pos) && CritterBlock.CanSitOn(tree.Level, pos, facing))
                tree.Place(pos, Resting(bug, facing));
        }
    }

    private static BlockState Resting(Block bug, Direction facing)
    {
        return bug.DefaultBlockState.SetValue(DirectionalBlock.Facing, facing);
    }
}

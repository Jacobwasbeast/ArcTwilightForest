using System.Collections.Generic;
using ArcTwilightForest.Critters;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Trees.Shapes;

internal static class TrunkBugs
{
    private const int Fewest = 11;
    private const int BugsPerRadius = 3;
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
        Random random = tree.Random;
        int most = BugsPerRadius * radius;
        int count = Fewest + random.NextInt(most) + random.NextInt(most);
        for (int i = 0; i < count; ++i)
        {
            int rise = (int)(height * random.NextDouble() * HighestPart) + height / 10;
            double turn = random.NextDouble();
            Block bug = random.NextBoolean() ? TwilightCritters.Firefly : TwilightCritters.Cicada;
            BlockPos pos = TreeAngle.Translate(foot.Above(rise), radius + 1, turn, TreeAngle.Level);
            Direction facing = TreeAngle.Facing(turn);
            if (tree.Covers(pos) && tree.Level.IsEmptyBlock(pos) && CritterBlock.CanSitOn(tree.Level, pos, facing))
                tree.Place(pos, Resting(bug, facing));
        }
    }

    private static BlockState Resting(Block bug, Direction facing)
    {
        return bug.DefaultBlockState.SetValue(DirectionalBlock.Facing, facing);
    }
}

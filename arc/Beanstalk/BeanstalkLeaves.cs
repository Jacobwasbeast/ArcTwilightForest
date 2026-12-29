using System;
using ArcTwilightForest.Building;
using ArcTwilightForest.Trees;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Beanstalk;

internal static class BeanstalkLeaves
{
    private const int Reach = 2;

    internal static void Place(Level level, BlockPos center)
    {
        level.SetBlockAndUpdate(center, TwilightMasonry.HugeStalk.DefaultBlockState);
        for (int x = -Reach; x <= Reach; ++x)
        {
            for (int z = -Reach; z <= Reach; ++z)
            {
                int far = Math.Max(Math.Abs(x), Math.Abs(z));
                if (Math.Abs(x) + Math.Abs(z) < Reach * 2)
                    PlaceLeaf(level, center.Offset(x, 0, z));
                if (far == Reach)
                    continue;
                PlaceLeaf(level, center.Offset(x, -1, z));
                PlaceLeaf(level, center.Offset(x, 1, z));
            }
        }
    }

    private static void PlaceLeaf(Level level, BlockPos pos)
    {
        BlockState state = level.GetBlockState(pos);
        if (state.GetMaterial() == Material.Air || state.GetMaterial() == Material.Leaves)
            level.SetBlock(pos, TwilightTrees.BeanstalkLeaves.DefaultBlockState, Block.UpdateClients, false);
    }
}

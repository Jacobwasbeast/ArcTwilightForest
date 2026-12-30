using System;
using ConsolesForever.Core;

namespace ArcTwilightForest.Trees.Shapes;

internal static class BranchBlob
{
    internal static void PlaceLeaves(TreePlacer tree, BlockPos center, int radius)
    {
        Fill(tree, center, radius, true, tree.ReplaceWithLeaf);
    }

    internal static void Fill(TreePlacer tree, BlockPos center, int radius, bool isRough, Action<BlockPos> place)
    {
        for (int x = -radius; x <= radius; ++x)
        {
            for (int y = -radius; y <= radius; ++y)
            {
                for (int z = -radius; z <= radius; ++z)
                {
                    int large = Math.Max(Math.Abs(x), Math.Max(Math.Abs(y), Math.Abs(z)));
                    int small = Math.Min(Math.Abs(x), Math.Min(Math.Abs(y), Math.Abs(z)));
                    int middle = Math.Abs(x) + Math.Abs(y) + Math.Abs(z) - large - small;
                    int distance = large + (2 * middle + small) / 4;
                    if (distance < radius || distance == radius && (!isRough || KeepsEdge(tree, large, middle, small)))
                        place(center.Offset(x, y, z));
                }
            }
        }
    }

    private static bool KeepsEdge(TreePlacer tree, int large, int middle, int small)
    {
        if (small != middle || small == 0 && large != 0)
            return true;
        return large != small && tree.Random.NextBoolean();
    }
}

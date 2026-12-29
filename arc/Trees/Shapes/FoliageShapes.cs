using System;
using ConsolesForever.Core;

namespace ArcTwilightForest.Trees.Shapes;

internal static class FoliageShapes
{
    private const int EdgeOdds = 3;
    private const int CornerOffset = 3;
    private const int CornerDistance = 6;

    internal static void PlaceTurned(TreePlacer tree, BlockPos center, int x, int z)
    {
        tree.PlaceLeaf(center.Offset(x, 0, z));
        tree.PlaceLeaf(center.Offset(-x, 0, -z));
        tree.PlaceLeaf(center.Offset(-z, 0, x));
        tree.PlaceLeaf(center.Offset(z, 0, -x));
    }

    internal static void PlaceDisc(TreePlacer tree, BlockPos center, float radius)
    {
        tree.PlaceLeaf(center);
        for (int x = 0; x <= radius; ++x)
        {
            for (int z = 1; z <= radius; ++z)
            {
                if (DiscDistance(x, z) <= radius)
                    PlaceTurned(tree, center, x, z);
            }
        }
    }

    internal static void PlaceRoughBall(TreePlacer tree, BlockPos center, float radius)
    {
        for (int y = 0; y <= radius; ++y)
        {
            tree.PlaceLeaf(center.Above(y));
            tree.PlaceLeaf(center.Below(y));
        }

        float limit = radius * radius;
        for (int x = 0; x <= radius; ++x)
        {
            for (int z = 1; z <= radius; ++z)
            {
                if (x * x + z * z > limit)
                    continue;
                PlaceTurned(tree, center, x, z);
                for (int y = 1; y <= radius && x * x + z * z + y * y <= limit; ++y)
                {
                    bool isEdge = (x + 1) * (x + 1) + z * z + y * y > limit &&
                                  x * x + (z + 1) * (z + 1) + y * y > limit;
                    PlaceRough(tree, center.Above(y), x, z, isEdge);
                    PlaceRough(tree, center.Below(y), x, z, isEdge);
                }
            }
        }
    }

    private static int DiscDistance(int x, int z)
    {
        if (x == CornerOffset && z == CornerOffset)
            return CornerDistance;
        return Math.Max(x, z) + Math.Min(x, z) / 2;
    }

    private static void PlaceRough(TreePlacer tree, BlockPos center, int x, int z, bool isEdge)
    {
        if (!isEdge)
        {
            PlaceTurned(tree, center, x, z);
            return;
        }

        PlaceSometimes(tree, center.Offset(x, 0, z));
        PlaceSometimes(tree, center.Offset(-x, 0, -z));
        PlaceSometimes(tree, center.Offset(-z, 0, x));
        PlaceSometimes(tree, center.Offset(z, 0, -x));
    }

    private static void PlaceSometimes(TreePlacer tree, BlockPos pos)
    {
        if (tree.Random.NextInt(EdgeOdds) != 0)
            tree.PlaceLeaf(pos);
    }
}

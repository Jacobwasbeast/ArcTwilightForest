using System;
using ArcTwilightForest.Trees;
using ArcTwilightForest.Trees.Features;
using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Terrain.Features;

internal sealed class SnowSpruceFeature : TwilightTreeFeature
{
    private static readonly TreeClearance s_clearance = new(2, 0, 2);

    internal SnowSpruceFeature(TreePalette palette) : base(palette, false)
    {
    }

    protected override bool Grow(TreePlacer tree, BlockPos origin)
    {
        Random random = tree.Random;
        int height = 5 + random.NextInt(3) + random.NextInt(2);
        if (!HasRoom(tree.Level, origin, height, s_clearance))
            return false;
        int rows = Math.Max(4, height - 1 - random.NextInt(2));
        int widest = 2 + random.NextInt(2);
        int offset = random.NextInt(3);
        for (int y = 0; y < height; ++y)
            tree.PlaceLog(origin.Above(y));
        int radius = random.NextInt(2);
        int limit = 1;
        int narrowest = 0;
        for (int y = offset; y >= -rows; --y)
        {
            PlaceRow(tree, origin.Above(height + y), radius);
            if (radius < limit)
            {
                ++radius;
                continue;
            }

            radius = narrowest;
            narrowest = 1;
            limit = Math.Min(limit + 1, widest);
        }

        return true;
    }

    private static void PlaceRow(TreePlacer tree, BlockPos center, int radius)
    {
        for (int x = -radius; x <= radius; ++x)
        {
            for (int z = -radius; z <= radius; ++z)
            {
                if (radius == 0 || Math.Abs(x) != radius || Math.Abs(z) != radius)
                    tree.PlaceLeaf(center.Offset(x, 0, z));
            }
        }
    }
}

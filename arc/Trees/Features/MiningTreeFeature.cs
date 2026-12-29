using System;
using ArcTwilightForest.MagicWood;
using ArcTwilightForest.Trees.Shapes;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Trees.Features;

internal sealed class MiningTreeFeature : TwilightTreeFeature
{
    private const int Height = 9;
    private const int LongestArm = 5;

    internal MiningTreeFeature(TreePalette palette, bool notifies) : base(palette, notifies)
    {
    }

    protected override bool Grow(TreePlacer tree, BlockPos origin)
    {
        if (origin.Y + Height + 1 >= Level.MaxBuildHeight ||
            !TreeSpace.IsSoil(tree.Level.GetBlockState(origin.Below())))
            return false;
        for (int y = 0; y <= Height; ++y)
            tree.PlaceLog(origin.Above(y));
        PlaceArm(tree, origin.Above(Height), Direction.South);
        PlaceArm(tree, origin.Above(Height), Direction.North);
        tree.PlaceCore(origin.Above(), TwilightMagicWood.MiningCore);
        TreeRoots.Living.Place(tree, origin);
        return true;
    }

    private static void PlaceArm(TreePlacer tree, BlockPos top, Direction direction)
    {
        for (int i = 1; i <= LongestArm; ++i)
        {
            BlockPos pos = top.Relative(direction, i).Below(Math.Max(0, i - 2));
            tree.PlaceWood(pos);
            PlaceLeaves(tree, pos, i == 1);
        }
    }

    private static void PlaceLeaves(TreePlacer tree, BlockPos center, bool isBushy)
    {
        for (int x = -1; x <= 1; ++x)
        {
            for (int y = -1; y <= 1; ++y)
            {
                for (int z = -1; z <= 1; ++z)
                {
                    if (isBushy || y == 0 || x == 0)
                        tree.PlaceLeaf(center.Offset(x, y, z));
                }
            }
        }
    }
}

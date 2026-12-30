using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Trees.Features;

internal sealed class DarkTreeFeature : BranchingTreeFeature
{
    private const int ClearRows = 4;

    internal DarkTreeFeature(TreePalette palette, bool notifies) : base(palette, notifies)
    {
    }

    protected override bool Grow(TreePlacer tree, BlockPos origin)
    {
        return TreeSpace.FindSoil(tree.Level, origin, 0, out BlockPos foot) && CanStand(tree.Level, foot) &&
               base.Grow(tree, foot);
    }

    private static bool CanStand(Level level, BlockPos foot)
    {
        for (int y = 0; y < ClearRows; ++y)
        {
            if (!TreeSpace.IsFree(level.GetBlockState(foot.Above(y))))
                return false;
        }

        foreach (Direction direction in DirectionPlane.Horizontal.Iterator())
        {
            if (TreeSpace.IsLog(level.GetBlockState(foot.Relative(direction))))
                return false;
        }

        return true;
    }
}

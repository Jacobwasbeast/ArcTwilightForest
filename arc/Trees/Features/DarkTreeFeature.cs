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
        return FindGround(tree.Level, origin, out BlockPos foot) && CanStand(tree.Level, foot) &&
               base.Grow(tree, foot);
    }

    private static bool FindGround(Level level, BlockPos origin, out BlockPos foot)
    {
        for (foot = origin; foot.Y > 0; foot = foot.Below())
        {
            BlockState ground = level.GetBlockState(foot.Below());
            if (TreeSpace.IsSoil(ground))
                return true;
            if (ground.GetMaterial() == Material.Stone || ground.GetMaterial() == Material.Sand)
                return false;
        }

        return false;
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

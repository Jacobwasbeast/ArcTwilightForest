using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Trees.Features;

internal abstract class TwilightTreeFeature : Feature
{
    private readonly TreePalette _palette;

    protected TwilightTreeFeature(TreePalette palette, bool notifies) : base(notifies) => _palette = palette;

    public override bool Place(Level level, Random random, BlockPos origin)
    {
        return Grow(new TreePlacer(level, random, _palette, DoBlockNotify), origin);
    }

    protected abstract bool Grow(TreePlacer tree, BlockPos origin);

    protected static bool HasRoom(Level level, BlockPos origin, int height, TreeClearance clearance)
    {
        if (origin.Y < 1 || origin.Y + height + 1 > Level.MaxBuildHeight)
            return false;
        for (int y = 0; y <= height + 1; ++y)
        {
            int radius = y < clearance.LowRows ? clearance.LowRadius : clearance.HighRadius;
            for (int x = -radius; x <= radius; ++x)
            {
                for (int z = -radius; z <= radius; ++z)
                {
                    BlockState state = level.GetBlockState(origin.Offset(x, y, z));
                    if (!TreeSpace.IsFree(state) && !TreeSpace.IsLog(state))
                        return false;
                }
            }
        }

        return true;
    }
}

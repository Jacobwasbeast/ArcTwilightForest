using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Building;

internal static class SturdySides
{
    internal static bool Has(LevelSource levelSource, BlockPos pos, Direction side)
    {
        BlockState state = levelSource.GetBlockState(pos);
        Block block = state.GetBlock();
        return !ThinFenceBlock.IsExceptionBlockForAttachingPlusPiston(block)
               && state.GetBlockFaceShape(levelSource, pos, side) == BlockFaceShape.Solid;
    }

    internal static bool HasOrLeaves(LevelSource levelSource, BlockPos pos, Direction side)
    {
        return levelSource.GetBlock(pos) is LeafBlock || Has(levelSource, pos, side);
    }
}

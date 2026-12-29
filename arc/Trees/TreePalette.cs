using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;

namespace ArcTwilightForest.Trees;

internal sealed record TreePalette(BlockState Log, BlockState Wood, BlockState Leaves)
{
    internal static TreePalette Of(Block log, Block wood, Block leaves)
    {
        return new TreePalette(log.DefaultBlockState, wood.DefaultBlockState, leaves.DefaultBlockState);
    }
}

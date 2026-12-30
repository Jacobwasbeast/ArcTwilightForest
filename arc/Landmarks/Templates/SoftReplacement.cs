using ArcTwilightForest.Trees;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Landmarks.Templates;

internal sealed class SoftReplacement : BlockChange
{
    private SoftReplacement()
    {
    }

    internal static SoftReplacement Rule { get; } = new();

    internal override BlockState Change(Level level, BlockPos pos, BlockState state)
    {
        BlockState present = level.GetBlockState(pos);
        return TreeSpace.IsGround(present) || IsSlender(present) && !IsSlender(state) ? state : null;
    }

    private static bool IsSlender(BlockState state) =>
        state.GetBlock() is FenceBlock or WallBlock or SlabBlock or StairBlock;
}

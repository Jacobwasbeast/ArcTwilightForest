using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;

namespace ArcTwilightForest.Building;

internal static class StateCopy
{
    internal static BlockState Carry(BlockState from, Block to)
    {
        BlockState state = to.DefaultBlockState;
        foreach (Property property in state.GetProperties())
            if (from.HasProperty(property))
                state = state.SetBoxedValue(property, from.GetBoxedValue(property));
        return state;
    }
}

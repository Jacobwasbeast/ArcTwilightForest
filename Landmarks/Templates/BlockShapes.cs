using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;

namespace ArcTwilightForest.Landmarks.Templates;

internal static class BlockShapes
{
    internal static BlockState Copy(BlockState from, Block to)
    {
        BlockState state = to.DefaultBlockState;
        foreach (Property property in from.GetProperties())
        {
            if (state.HasProperty(property))
                state = state.SetBoxedValue(property, from.GetBoxedValue(property));
        }

        return state;
    }
}

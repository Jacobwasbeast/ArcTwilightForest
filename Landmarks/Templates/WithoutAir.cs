using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Landmarks.Templates;

internal sealed class WithoutAir : BlockChange
{
    private WithoutAir()
    {
    }

    internal static WithoutAir Rule { get; } = new();

    internal override BlockState Change(Level level, BlockPos pos, BlockState state) =>
        state.GetMaterial() == Material.Air ? null : state;
}

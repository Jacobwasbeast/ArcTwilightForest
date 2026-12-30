using Arc;
using ArcTwilightForest.Materials;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Blocks.States;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(FireBlock))]
public static class FieryFireHooks
{
    [WrapCall("Tick", "BlockState::GetBlock")]
    public static bool FindingFuel(BlockState state, ref Block result)
    {
        if (state.GetBlock() is not FieryBlock)
            return true;
        result = GameBlocks.Netherrack;
        return false;
    }
}

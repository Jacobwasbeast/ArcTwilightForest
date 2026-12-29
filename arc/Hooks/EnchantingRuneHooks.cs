using Arc;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Crafting;
using ConsolesForever.Blocks.States;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(EnchantmentTableBlock))]
public static class EnchantingRuneHooks
{
    [WrapCall("AnimateTick", "BlockState::GetBlock")]
    public static bool FindingShelves(BlockState state, ref Block result)
    {
        return EnchantingShelfHooks.Replace(state, ref result);
    }
}

using Arc;
using ArcTwilightForest.Building;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Menus;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(EnchantmentMenu))]
public static class EnchantingShelfHooks
{
    internal static bool Replace(BlockState state, ref Block result)
    {
        if (state.GetBlock() != TwilightMasonry.CanopyShelf)
            return true;
        result = GameBlocks.Bookshelf;
        return false;
    }

    [WrapCall("SlotsChanged", "BlockState::GetBlock", ExpectedMatches = 6)]
    public static bool CountingShelves(BlockState state, ref Block result) => Replace(state, ref result);
}

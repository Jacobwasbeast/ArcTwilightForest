using Arc;
using ArcTwilightForest.Soil;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Items.Food;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(SeedFoodItem))]
public static class SeedFoodItemHooks
{
    [WrapCall("UseOn", "BlockState::GetBlock", ExpectedMatches = 1)]
    public static bool CheckingSoil(BlockState state, ref Block result)
    {
        if (state.GetBlock() is not UberousSoilBlock)
            return true;
        result = GameBlocks.Farmland;
        return false;
    }
}

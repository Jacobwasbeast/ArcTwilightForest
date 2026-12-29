using Arc;
using ArcTwilightForest.Soil;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(MushroomBlock))]
public static class MushroomSoilHooks
{
    [Inject("MayPlaceOn", At.Return)]
    public static void Placing(MushroomBlock self, Level level, BlockPos pos, BlockState state, ref CallbackInfo ci,
        ref bool result)
    {
        result |= state.GetBlock() is UberousSoilBlock;
    }

    [Inject("CanSurvive", At.Return)]
    public static void Surviving(MushroomBlock self, Level level, BlockPos pos, BlockState state, ref CallbackInfo ci,
        ref bool result)
    {
        result |= level.GetBlock(pos.Below()) is UberousSoilBlock;
    }
}

using Arc;
using ArcTwilightForest.Soil;
using ConsolesForever.Blocks.Plants.Crops;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(StemBlock))]
public static class StemSoilHooks
{
    [Inject("MayPlaceOn", At.Return)]
    public static void Checking(StemBlock self, Level level, BlockPos pos, BlockState state, ref CallbackInfo ci,
        ref bool result)
    {
        result |= state.GetBlock() is UberousSoilBlock;
    }
}

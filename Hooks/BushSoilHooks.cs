using Arc;
using ArcTwilightForest.Soil;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(Bush))]
public static class BushSoilHooks
{
    [Inject("MayPlaceOn", At.Return)]
    public static void Checking(Bush self, Level level, BlockPos pos, BlockState state, ref CallbackInfo ci,
        ref bool result)
    {
        result |= state.GetBlock() is UberousSoilBlock;
    }
}

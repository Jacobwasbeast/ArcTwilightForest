using Arc;
using ArcTwilightForest.Candles;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels.Chunks;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(LevelChunk))]
public static class CandleWaterHooks
{
    [Inject("SetExtraBlock", At.Return)]
    public static void Flooded(LevelChunk self, BlockPos pos, BlockState state, ref CallbackInfo ci,
        ref BlockState result)
    {
        if (result == null || self.Level.IsClientSide || state.GetMaterial() != Material.Water)
            return;
        BlockState flooded = self.GetBlockState(pos);
        if (CandleFlames.IsLit(flooded))
            self.Level.AddToTickNextTick(pos, flooded.GetBlock(), 1);
    }
}

using Arc;
using ArcTwilightForest.Rendering.Woods;
using ArcTwilightForest.Woods.Signs;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.BlockEntities;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(SignRenderer))]
public static class SignDrawingHooks
{
    [Inject("Render", At.Head)]
    public static void Draw(SignRenderer self, BlockEntity blockEntity, double x, double y, double z,
        float partialTicks, int breakProgress, bool translucent, float alpha, bool useDisplayList,
        ref CallbackInfo ci)
    {
        if (!blockEntity.HasLevel())
            return;
        BlockState state = blockEntity.Level.GetBlockState(blockEntity.Pos);
        if (state.GetBlock() is not HangingSignBlock block)
            return;
        HangingSignDrawing.Draw(self, (SignBlockEntity)blockEntity, block, state, x, y, z, breakProgress);
        ci.Cancel();
    }
}

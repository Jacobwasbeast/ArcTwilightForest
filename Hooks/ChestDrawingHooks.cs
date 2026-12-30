using Arc;
using ArcTwilightForest.Rendering.Woods;
using ArcTwilightForest.Woods.Chests;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.BlockEntities;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(ChestRenderer))]
public static class ChestDrawingHooks
{
    [Inject("Render", At.Head)]
    public static void Draw(ChestRenderer self, BlockEntity blockEntity, double x, double y, double z, float a,
        int breakProgress, bool translucent, float alpha, bool useDisplayList, ref CallbackInfo ci)
    {
        if (!blockEntity.HasLevel())
            return;
        BlockState state = blockEntity.Level.GetBlockState(blockEntity.Pos);
        if (state.GetBlock() is not WoodChestBlock block)
            return;
        WoodChestDrawing.Draw((ChestBlockEntity)blockEntity, block, state, x, y, z, a, breakProgress, translucent,
            alpha, useDisplayList);
        ci.Cancel();
    }
}

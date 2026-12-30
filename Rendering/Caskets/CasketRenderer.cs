using ArcTwilightForest.Caskets;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;

namespace ArcTwilightForest.Rendering.Caskets;

internal sealed class CasketRenderer : BlockEntityRenderer
{
    private readonly CasketModel _model;

    internal CasketRenderer(CasketModel model) => _model = model;

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        BlockState state = blockEntity.Level.GetBlockState(blockEntity.Pos);
        if (state.GetBlock() is not CasketBlock)
            return;
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x, (float)y, (float)z);
        CasketRendering.Turn(state.GetValue(CasketBlock.Facing));
        BindTexture(state.GetBlock() is KeepsakeCasketBlock
            ? CasketModel.Keepsakes[state.GetValue(KeepsakeCasketBlock.Wear)]
            : CasketModel.SkullChest);
        _model.Draw(((CasketBlockEntity)blockEntity).GetOpenness(a), useDisplayList);
        GlStateManager.PopMatrix();
    }
}

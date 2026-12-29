using ArcTwilightForest.Critters;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;

namespace ArcTwilightForest.Rendering.Critters;

internal sealed class CicadaRenderer : BlockEntityRenderer
{
    private readonly CicadaModel _model;

    internal CicadaRenderer(CicadaModel model) => _model = model;

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        var cicada = (CicadaBlockEntity)blockEntity;
        if (!CritterPose.TryEnter(cicada, x, y, z, cicada.Turn.Degrees))
            return;
        BindTexture(_model.Texture);
        _model.Draw(useDisplayList);
        GlStateManager.PopMatrix();
    }
}

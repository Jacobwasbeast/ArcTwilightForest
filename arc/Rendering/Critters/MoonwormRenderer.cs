using ArcTwilightForest.Critters;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;

namespace ArcTwilightForest.Rendering.Critters;

internal sealed class MoonwormRenderer : BlockEntityRenderer
{
    private readonly MoonwormModel _model;

    internal MoonwormRenderer(MoonwormModel model) => _model = model;

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        var moonworm = (MoonwormBlockEntity)blockEntity;
        if (!CritterPose.TryEnter(moonworm, x, y, z, moonworm.Crawl.Degrees))
            return;
        BindTexture(_model.Texture);
        _model.Draw(moonworm.Crawl, a, useDisplayList);
        GlStateManager.PopMatrix();
    }
}

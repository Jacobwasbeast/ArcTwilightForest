using ArcTwilightForest.Critters;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;

namespace ArcTwilightForest.Rendering.Critters;

internal sealed class FireflyRenderer : BlockEntityRenderer
{
    private readonly FireflyModel _model;

    internal FireflyRenderer(FireflyModel model) => _model = model;

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        var firefly = (FireflyBlockEntity)blockEntity;
        if (!CritterPose.TryEnter(firefly, x, y, z, firefly.Turn.Degrees))
            return;
        BindTexture(_model.Texture);
        _model.Draw(firefly.Glow, null, useDisplayList);
        GlStateManager.PopMatrix();
    }
}

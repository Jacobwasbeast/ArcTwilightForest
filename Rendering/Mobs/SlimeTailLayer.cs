using ConsolesForever.Client.Renderer.Entities.Layers;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Mobs;

internal sealed class SlimeTailLayer : RenderLayer
{
    private readonly SlimeBeetleModel _model;

    internal SlimeTailLayer(SlimeBeetleModel model) => _model = model;

    public override void Render(LivingEntity entity, float limbSwing, float limbSwingAmount, float partialTicks,
        float ageInTicks, float netHeadYaw, float headPitch, float scale, bool useDisplayList)
    {
        if (entity.IsInvisible())
            return;
        GlStateManager.EnableBlend();
        GlStateManager.BlendFunc(4, 5);
        _model.DrawSlime(scale);
        GlStateManager.DisableBlend();
    }

    public override bool ColorsOnDamage() => true;
}

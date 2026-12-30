using ArcTwilightForest.Rendering.Critters;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.Entities.Layers;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Mobs;

internal sealed class GlowingLinesLayer : RenderLayer
{
    private const float Swell = 1.025f;

    private readonly LivingEntityRenderer _renderer;
    private readonly ResourceLocation _lines;

    internal GlowingLinesLayer(LivingEntityRenderer renderer, ResourceLocation lines)
    {
        _renderer = renderer;
        _lines = lines;
    }

    public override void Render(LivingEntity entity, float limbSwing, float limbSwingAmount, float partialTicks,
        float ageInTicks, float netHeadYaw, float headPitch, float scale, bool useDisplayList)
    {
        _renderer.BindTexture(_lines);
        GlStateManager.PushMatrix();
        GlStateManager.Scalef(Swell, Swell, Swell);
        GlowingPass.Begin(1.0f);
        _renderer.GetModel().Render(entity, limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale,
            useDisplayList);
        GlowingPass.End(entity);
        GlStateManager.PopMatrix();
    }

    public override bool ColorsOnDamage() => false;
}

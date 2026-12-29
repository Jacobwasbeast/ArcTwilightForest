using System;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Mobs.Ice;

internal class IceRenderer : ForestMobRenderer
{
    private const float Opacity = 0.6f;
    private const float BounceRate = 0.2f;
    private const float BounceHeight = 0.15f;

    internal IceRenderer(EntityRenderDispatcher dispatcher, Model model, float shadow, string texture) : base(
        dispatcher, model, shadow, new MobTextures(texture))
    {
    }

    public override void Scale(LivingEntity entity, float partialTicks) => GlStateManager.Translatef(0.0f,
        MathF.Sin((entity.TickCount + partialTicks) * BounceRate) * BounceHeight, 0.0f);

    public override void RenderModel(LivingEntity entity, float limbSwing, float limbSwingAmount, float ageInTicks,
        float netHeadYaw, float headPitch, float scale)
    {
        Translucency.Begin(1.0f, entity.IsAlive() ? Opacity : 1.0f);
        base.RenderModel(entity, limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale);
        Translucency.End();
    }
}

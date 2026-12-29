using System;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Mobs;

internal sealed class MistWolfRenderer : HostileWolfRenderer
{
    private const float BrightestLight = 15.0f;

    internal MistWolfRenderer(EntityRenderDispatcher dispatcher, float shadow, ResourceLocation texture, float size) :
        base(dispatcher, shadow, texture, texture, size)
    {
    }

    public override void RenderModel(LivingEntity entity, float limbSwing, float limbSwingAmount, float ageInTicks,
        float netHeadYaw, float headPitch, float scale)
    {
        float light = entity.Level.GetRawBrightness(new BlockPos(entity)) / BrightestLight;
        float mist = Math.Min(1.0f, light * 3.0f + 0.25f);
        float smoke = Math.Min(1.0f, light * 2.0f + 0.3f);
        GlStateManager.EnableBlend();
        GlStateManager.BlendFunc(4, 5);
        GlStateManager.Color4f(mist, mist, mist, smoke);
        base.RenderModel(entity, limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        GlStateManager.DisableBlend();
    }
}

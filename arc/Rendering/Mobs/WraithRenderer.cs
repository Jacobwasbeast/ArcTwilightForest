using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Mobs;

internal sealed class WraithRenderer : ForestHumanoidRenderer
{
    private const float Opacity = 0.6f;

    internal WraithRenderer(EntityRenderDispatcher dispatcher, float shadow) : base(dispatcher, new WraithModel(),
        shadow, "ghost")
    {
    }

    public override void RenderModel(LivingEntity entity, float limbSwing, float limbSwingAmount, float ageInTicks,
        float netHeadYaw, float headPitch, float scale)
    {
        GlStateManager.EnableBlend();
        GlStateManager.BlendFunc(4, 5);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, Opacity);
        base.RenderModel(entity, limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        GlStateManager.DisableBlend();
    }
}

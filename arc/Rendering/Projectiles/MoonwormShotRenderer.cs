using ArcTwilightForest.Rendering.Critters;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Projectiles;

internal sealed class MoonwormShotRenderer : EntityRenderer
{
    private readonly MoonwormModel _model = new();

    internal MoonwormShotRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher) => ShadowRadius = 0.25f;

    public override void Render(Entity entity, double x, double y, double z, float yaw, float partialTick)
    {
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x, (float)y + 0.5f, (float)z);
        GlStateManager.Scalef(-1.0f, -1.0f, -1.0f);
        GlStateManager.Rotatef(ProjectilePose.GetYaw(entity, partialTick) - 180.0f, 0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef(ProjectilePose.GetPitch(entity, partialTick), 0.0f, 0.0f, 1.0f);
        BindTexture(_model.Texture);
        GlStateManager.DisableCull();
        _model.Draw(null, partialTick, true);
        GlStateManager.EnableCull();
        GlStateManager.PopMatrix();
    }
}

using ArcTwilightForest.Geometry;
using ArcTwilightForest.Projectiles;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Projectiles;

internal sealed class SpikedBallRenderer : EntityRenderer
{
    private const float LinkSpacing = 1.5f;

    private readonly SpikedBallModel _model = new();

    internal SpikedBallRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher)
    {
    }

    public override void Render(Entity entity, double x, double y, double z, float yaw, float partialTick)
    {
        BindTexture(SpikedBallModel.Texture);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x, (float)y, (float)z);
        GlStateManager.PushMatrix();
        GlStateManager.Rotatef(ProjectilePose.GetYaw(entity, partialTick) - 90.0f, 0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef(ProjectilePose.GetPitch(entity, partialTick), 0.0f, 0.0f, 1.0f);
        GlStateManager.Scalef(-1.0f, -1.0f, 1.0f);
        _model.DrawBall();
        GlStateManager.PopMatrix();
        if (((SpikedBall)entity).Thrower is { } thrower)
            DrawChain(entity, thrower, partialTick);
        GlStateManager.PopMatrix();
    }

    private void DrawChain(Entity ball, LivingEntity thrower, float partialTick)
    {
        Vector3d end = GetPosition(thrower, partialTick) - GetPosition(ball, partialTick) +
                       new Vector3d(0.0, thrower.GetEyeHeight() - thrower.BbHeight / 2.0f, 0.0);
        double links = end.Length / LinkSpacing;
        Vector3d step = end.Normalize() * LinkSpacing;
        for (int i = 1; i < links; ++i)
        {
            Vector3d link = end - step * (links - i);
            GlStateManager.PushMatrix();
            GlStateManager.Translatef((float)link.X, (float)link.Y + ball.BbHeight / 2.0f, (float)link.Z);
            GlStateManager.Scalef(-1.0f, -1.0f, 1.0f);
            _model.DrawLink();
            GlStateManager.PopMatrix();
        }
    }

    private static Vector3d GetPosition(Entity entity, float partialTick) =>
        new(entity.Xo + (entity.X - entity.Xo) * partialTick, entity.Yo + (entity.Y - entity.Yo) * partialTick,
            entity.Zo + (entity.Z - entity.Zo) * partialTick);
}

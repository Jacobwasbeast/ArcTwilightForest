using System;
using ArcTwilightForest.Mobs.Bosses.DarkTower;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Mobs.Bosses;

internal sealed class UrGhastRenderer : MobRenderer
{
    private const float Shadow = 8.0f;
    private const float Size = 24.0f;
    private const float FullCharge = 20.0f;
    private const float SwellPower = 5.0f;

    private static readonly ResourceLocation s_asleep = MobTextures.Find("towerboss");
    private static readonly ResourceLocation s_watching = MobTextures.Find("towerboss_openeyes");
    private static readonly ResourceLocation s_shooting = MobTextures.Find("towerboss_fire");

    internal UrGhastRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher, new UrGhastModel(), Shadow)
    {
    }

    public override ResourceLocation GetTextureLocation(Entity entity)
    {
        var ghast = (UrGhast)entity;
        if (ghast.IsCharging || ghast.DeathTime > 0)
            return s_shooting;
        return ghast.IsWatching ? s_watching : s_asleep;
    }

    public override void Render(Entity entity, double x, double y, double z, float yaw, float partialTick)
    {
        if (((UrGhast)entity).DeathTime <= GhastFading.Burst)
            base.Render(entity, x, y, z, yaw, partialTick);
    }

    public override float GetFlipDegrees(LivingEntity entity) => 0.0f;

    public override void Scale(LivingEntity entity, float partialTicks)
    {
        float charge = MathF.Max(0.0f, ((UrGhast)entity).GetCharge(partialTicks) / FullCharge);
        float slimness = 1.0f / (MathF.Pow(charge, SwellPower) * 2.0f + 1.0f);
        float width = (Size + 1.0f / slimness) / 2.0f;
        GlStateManager.Scalef(width, (Size + slimness) / 2.0f, width);
    }
}

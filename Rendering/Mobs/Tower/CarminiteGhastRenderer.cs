using System;
using ArcTwilightForest.Mobs.Monsters.Tower;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Mobs.Tower;

internal sealed class CarminiteGhastRenderer : MobRenderer
{
    private static readonly ResourceLocation s_asleep = MobTextures.Find("towerghast");
    private static readonly ResourceLocation s_watching = MobTextures.Find("towerghast_openeyes");
    private static readonly ResourceLocation s_shooting = MobTextures.Find("towerghast_fire");

    private readonly bool _swells;

    internal CarminiteGhastRenderer(EntityRenderDispatcher dispatcher, float shadow, bool swells) : base(dispatcher,
        new CarminiteGhastModel(), shadow)
    {
        _swells = swells;
    }

    public override ResourceLocation GetTextureLocation(Entity entity)
    {
        var ghast = (CarminiteGhastguard)entity;
        if (ghast.IsCharging() || ghast.DeathTime > 0)
            return s_shooting;
        return ghast.IsWatching ? s_watching : s_asleep;
    }

    public override void Scale(LivingEntity entity, float partialTicks)
    {
        if (!_swells)
            return;
        float charge = ((CarminiteGhastguard)entity).GetCharge(partialTicks);
        float slimness = 1.0f / (MathF.Pow(charge, 5.0f) * 2.0f + 1.0f);
        float height = (8.0f + slimness) / 2.0f;
        float width = (8.0f + 1.0f / slimness) / 2.0f;
        GlStateManager.Scalef(width, height, width);
    }
}

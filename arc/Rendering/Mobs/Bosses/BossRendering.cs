using Arc.Api.Client.Rendering;
using ArcTwilightForest.Mobs.Bosses;
using ArcTwilightForest.Mobs.Bosses.Necromancy;
using ArcTwilightForest.Mobs.Bosses.YetiLair;
using ArcTwilightForest.Rendering.Projectiles;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Core;
using ConsolesForever.Entities.Effects;

namespace ArcTwilightForest.Rendering.Mobs.Bosses;

internal static class BossRendering
{
    private const float MinionTint = 0.5f;
    private const float FuriousMinionTint = 0.25f;
    private const float YetiShadow = 1.75f;

    internal static void Register()
    {
        BlockRenderLayerMap.Instance.PutBlocks(RenderLayer.GetCutout(), TwilightBosses.Naga.Spawner,
            TwilightBosses.Lich.Spawner, TwilightBosses.Minoshroom.Spawner, TwilightBosses.AlphaYeti.Spawner);
        MobRendering.Add(TwilightBosses.Naga.Mob, dispatcher => new NagaRenderer(dispatcher));
        MobRendering.Add(TwilightBosses.Lich.Mob, dispatcher => new LichRenderer(dispatcher));
        MobRendering.Add(TwilightLich.Minion, dispatcher => new TintedZombieRenderer(dispatcher,
            minion => minion.HasEffect(MobEffects.DamageBoost) ? FuriousMinionTint : MinionTint));
        MobRendering.Add(TwilightBosses.Minoshroom.Mob, dispatcher => new MinoshroomRenderer(dispatcher));
        MobRendering.Add(TwilightBosses.AlphaYeti.Mob,
            dispatcher => new ForestHumanoidRenderer(dispatcher, new AlphaYetiModel(), YetiShadow, "yetialpha"));
        EntityRendererRegistry renderers = EntityRendererRegistry.Instance;
        renderers.Register(TwilightLich.BoltType,
            (dispatcher, context) => new OrbRenderer(dispatcher, OrbRenderer.Twilight, false));
        renderers.Register(TwilightLich.BombType,
            (dispatcher, context) => new OrbRenderer(dispatcher, new ResourceLocation("minecraft", "item/magma_cream"),
                true));
        renderers.Register(TwilightYeti.IceType, (dispatcher, context) => new FallingBlockRenderer(dispatcher));
    }
}

using Arc.Api.Client.Rendering;
using ArcTwilightForest.Mobs.Bosses;
using ArcTwilightForest.Mobs.Bosses.Necromancy;
using ArcTwilightForest.Rendering.Projectiles;
using ConsolesForever.Core;
using ConsolesForever.Entities.Effects;

namespace ArcTwilightForest.Rendering.Mobs.Bosses;

internal static class BossRendering
{
    private const float MinionTint = 0.5f;
    private const float FuriousMinionTint = 0.25f;

    internal static void Register()
    {
        BlockRenderLayerMap.Instance.PutBlocks(RenderLayer.GetCutout(), TwilightBosses.Naga.Spawner,
            TwilightBosses.Lich.Spawner);
        MobRendering.Add(TwilightBosses.Naga.Mob, dispatcher => new NagaRenderer(dispatcher));
        MobRendering.Add(TwilightBosses.Lich.Mob, dispatcher => new LichRenderer(dispatcher));
        MobRendering.Add(TwilightLich.Minion, dispatcher => new TintedZombieRenderer(dispatcher,
            minion => minion.HasEffect(MobEffects.DamageBoost) ? FuriousMinionTint : MinionTint));
        EntityRendererRegistry renderers = EntityRendererRegistry.Instance;
        renderers.Register(TwilightLich.BoltType,
            (dispatcher, context) => new OrbRenderer(dispatcher, OrbRenderer.Twilight, false));
        renderers.Register(TwilightLich.BombType,
            (dispatcher, context) => new OrbRenderer(dispatcher, new ResourceLocation("minecraft", "item/magma_cream"),
                true));
    }
}

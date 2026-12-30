using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.Rendering;
using ArcTwilightForest.Mobs.Bosses;
using ArcTwilightForest.Mobs.Bosses.DarkTower;
using ArcTwilightForest.Mobs.Bosses.HydraLair;
using ArcTwilightForest.Mobs.Bosses.Necromancy;
using ArcTwilightForest.Mobs.Bosses.Stronghold;
using ArcTwilightForest.Mobs.Bosses.YetiLair;
using ArcTwilightForest.Rendering.Projectiles;
using ArcTwilightForest.Rendering.Spawners;
using ArcTwilightForest.Spawners;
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
            TwilightBosses.Lich.Spawner, TwilightBosses.Minoshroom.Spawner, TwilightBosses.AlphaYeti.Spawner,
            TwilightBosses.Hydra.Spawner, TwilightBosses.KnightPhantom.Spawner, TwilightBosses.UrGhast.Spawner,
            TwilightBosses.SnowQueen.Spawner, TwilightBosses.PlateauBoss.Spawner, TwilightSpawners.Sinister);
        MobRendering.Add(TwilightBosses.Naga.Mob, dispatcher => new NagaRenderer(dispatcher));
        MobRendering.Add(TwilightBosses.Lich.Mob, dispatcher => new LichRenderer(dispatcher));
        MobRendering.Add(TwilightLich.Minion, dispatcher => new TintedZombieRenderer(dispatcher,
            minion => minion.HasEffect(MobEffects.DamageBoost) ? FuriousMinionTint : MinionTint));
        MobRendering.Add(TwilightBosses.Minoshroom.Mob, dispatcher => new MinoshroomRenderer(dispatcher));
        MobRendering.Add(TwilightBosses.AlphaYeti.Mob,
            dispatcher => new ForestHumanoidRenderer(dispatcher, new AlphaYetiModel(), YetiShadow, "yetialpha"));
        MobRendering.Add(TwilightBosses.Hydra.Mob, dispatcher => new HydraRenderer(dispatcher));
        MobRendering.Add(TwilightBosses.KnightPhantom.Mob, dispatcher => new KnightPhantomRenderer(dispatcher));
        MobRendering.Add(TwilightBosses.UrGhast.Mob, dispatcher => new UrGhastRenderer(dispatcher));
        MobRendering.Add(TwilightBosses.SnowQueen.Mob, dispatcher => new SnowQueenRenderer(dispatcher));
        MobRendering.Add(TwilightBosses.PlateauBoss.Mob, dispatcher => new UnseenRenderer(dispatcher));
        BlockEntityRendererRegistry.Instance.Register(TwilightSpawners.SinisterType,
            dispatcher => new SinisterSpawnerRenderer());
        ClientTickEvents.EndClientTick.Register(client => GhastRain.Tick());
        EntityRendererRegistry renderers = EntityRendererRegistry.Instance;
        renderers.Register(TwilightLich.BoltType,
            (dispatcher, context) => new OrbRenderer(dispatcher, OrbRenderer.Twilight, false));
        renderers.Register(TwilightLich.BombType,
            (dispatcher, context) => new OrbRenderer(dispatcher, new ResourceLocation("minecraft", "item/magma_cream"),
                true));
        renderers.Register(TwilightKnights.WeaponType,
            (dispatcher, context) => new ThrownWeaponRenderer(dispatcher, context.GetItemRenderer()));
        renderers.Register(TwilightHydra.MortarType, (dispatcher, context) => new HydraMortarRenderer(dispatcher));
        renderers.Register(TwilightYeti.IceType, (dispatcher, context) => new FallingBlockRenderer(dispatcher));
    }
}

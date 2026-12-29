using Arc.Api.Client.Rendering;
using Arc.Api.Util;
using ArcTwilightForest.Rendering.Mobs;
using ArcTwilightForest.Rendering.Projectiles;
using ArcTwilightForest.Scepters;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Scepters;

internal static class ScepterRendering
{
    private const float ZombieTint = 0.25f;

    internal static void Register()
    {
        EntityRendererRegistry renderers = EntityRendererRegistry.Instance;
        renderers.Register(TwilightScepters.BoltType,
            (dispatcher, context) => new OrbRenderer(dispatcher, OrbRenderer.Twilight, false));
        renderers.Register(TwilightScepters.ZombieType,
            (dispatcher, context) => new TintedZombieRenderer(dispatcher, zombie => ZombieTint));
        LivingEntityFeatureRendererRegistrationCallback.Event.Register((type, renderer, helper) =>
        {
            if (EntityType.ETYPEDerivedFrom(EntityType.Player, type))
                helper.Register(new ShieldLayer(renderer, Fortification.GetCount));
        });
        HudLayerRegistry.AttachAfter(VanillaHudLayers.Health, new Identifier(TwilightForestMod.Id, "raised_shields"),
            ShieldCount.Draw);
        DrawnItems.Register(TwilightScepters.MysticCrown, "mystic_crown", CrownModel.DrawItem);
        LifeTrailView.Register();
        MagicTrailView.Register();
    }
}

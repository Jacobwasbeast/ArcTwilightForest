using Arc.Api.Client.Rendering;
using Arc.Api.Util;
using ArcTwilightForest.Scepters;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Scepters;

internal static class ScepterRendering
{
    internal static void Register()
    {
        EntityRendererRegistry renderers = EntityRendererRegistry.Instance;
        renderers.Register(TwilightScepters.BoltType, (dispatcher, context) => new TwilightBoltRenderer(dispatcher));
        renderers.Register(TwilightScepters.ZombieType, (dispatcher, context) => new LoyalZombieRenderer(dispatcher));
        LivingEntityFeatureRendererRegistrationCallback.Event.Register((type, renderer, helper) =>
        {
            if (EntityType.ETYPEDerivedFrom(EntityType.Player, type))
                helper.Register(new ShieldLayer(renderer, Fortification.GetCount));
        });
        HudLayerRegistry.AttachAfter(VanillaHudLayers.Health, new Identifier(TwilightForestMod.Id, "raised_shields"),
            ShieldCount.Draw);
        DrawnItems.Register(TwilightScepters.MysticCrown, "mystic_crown", CrownModel.DrawItem);
        LifeTrailView.Register();
    }
}

using Arc.Api.Client.Rendering;
using ArcTwilightForest.Mobs.Monsters.Ice;
using ArcTwilightForest.Projectiles;
using ConsolesForever.Client.Renderer.Entities.Projectiles;
using ConsolesForever.Items;

namespace ArcTwilightForest.Rendering.Mobs.Ice;

internal static class IceRendering
{
    private const float CoreShadow = 0.4f;
    private const float SmallShadow = 0.25f;

    internal static void Register()
    {
        MobRendering.Add(IceMonsters.StableCore,
            dispatcher => new IceRenderer(dispatcher, new StableIceCoreModel(), CoreShadow, "iceshooter"));
        MobRendering.Add(IceMonsters.UnstableCore,
            dispatcher => new UnstableIceCoreRenderer(dispatcher, CoreShadow));
        MobRendering.Add(IceMonsters.IceCrystal,
            dispatcher => new IceRenderer(dispatcher, new IceCrystalModel(), SmallShadow, "icecrystal"));
        MobRendering.Add(IceMonsters.SnowGuardian, dispatcher =>
            new ForestHumanoidRenderer(dispatcher, new UnseenHumanoidModel(), SmallShadow, "icecrystal").WearArmour());
        EntityRendererRegistry.Instance.Register(TwilightProjectiles.IceSnowballType,
            (dispatcher, context) => new ThrownItemRenderer(dispatcher, Items.Snowball));
    }
}

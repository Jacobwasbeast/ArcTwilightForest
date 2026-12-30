using Arc.Api.Client.Rendering;
using ArcTwilightForest.Mobs.Monsters;
using ArcTwilightForest.Projectiles;
using ArcTwilightForest.Rendering.Projectiles;
using ConsolesForever.Client.Renderer.Entities.Projectiles;
using ConsolesForever.Items;

namespace ArcTwilightForest.Rendering.Mobs;

internal static class LairRendering
{
    private const float Shadow = 0.625f;
    private const float FireBeetleShadow = 0.8f;
    private const float PinchBeetleShadow = 0.6f;

    internal static void Register()
    {
        MobRendering.Add(LairMonsters.FireBeetle, dispatcher => new ForestMobRenderer(dispatcher,
            new BeetleModel("fire_beetle", true), FireBeetleShadow, new MobTextures("firebeetle")));
        MobRendering.Add(LairMonsters.PinchBeetle, dispatcher => new ForestMobRenderer(dispatcher,
            new PinchBeetleModel(), PinchBeetleShadow, new MobTextures("pinchbeetle")));
        MobRendering.Add(LairMonsters.SlimeBeetle, dispatcher => new SlimeBeetleRenderer(dispatcher));
        MobRendering.Add(LairMonsters.HelmetCrab, dispatcher => new HelmetCrabRenderer(dispatcher));
        MobRendering.Add(LairMonsters.Troll,
            dispatcher => new ForestHumanoidRenderer(dispatcher, new TrollModel(), Shadow, "troll"));
        MobRendering.Add(LairMonsters.Yeti,
            dispatcher => new ForestHumanoidRenderer(dispatcher, new YetiModel(), Shadow, "yeti2"));
        MobRendering.Add(LairMonsters.BlockChainGoblin, dispatcher => new BlockChainGoblinRenderer(dispatcher));
        MobRendering.Add(LairMonsters.LowerGoblinKnight, dispatcher => new ForestHumanoidRenderer(dispatcher,
            new LowerGoblinKnightModel(), Shadow, "doublegoblin"));
        MobRendering.Add(LairMonsters.UpperGoblinKnight, dispatcher => new UpperGoblinKnightRenderer(dispatcher));
        EntityRendererRegistry.Instance.Register(TwilightProjectiles.SlimeBlobType,
            (dispatcher, context) => new ThrownItemRenderer(dispatcher, Items.SlimeBall));
        EntityRendererRegistry.Instance.Register(TwilightProjectiles.ThrownBlockType,
            (dispatcher, context) => new ThrownBlockRenderer(dispatcher));
    }
}

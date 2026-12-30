using System;
using Arc.Api.Client.Rendering;
using ArcTwilightForest.Mobs;
using ArcTwilightForest.Mobs.Monsters;
using ArcTwilightForest.Projectiles;
using ArcTwilightForest.Rendering.Shapes;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Entities.Projectiles;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcTwilightForest.Rendering.Mobs;

internal static class MonsterRendering
{
    private const float SmallShadow = 0.4f;
    private const float Shadow = 0.5f;
    private const float WideShadow = 0.625f;
    private const float LargeWolf = 1.9f;

    internal static void Register()
    {
        AddSpider(TwilightMonsters.HedgeSpider, 0.8f, "hedgespider", 1.0f);
        AddSpider(TwilightMonsters.KingSpider, 1.25f, "kingspider", 1.9f);
        AddSpider(TwilightMonsters.SwarmSpider, 0.25f, "swarmspider", 0.5f);
        AddHumanoid(TwilightMonsters.Kobold, () => new KoboldModel(), SmallShadow, "kobold");
        AddHumanoid(TwilightMonsters.Minotaur, () => new ShapeHumanoidModel("minotaur"), WideShadow, "minotaur");
        AddHumanoid(TwilightMonsters.SkeletonDruid, () => new SkeletonDruidModel(), Shadow, "skeletondruid");
        AddRedcap(TwilightMonsters.Redcap, "redcap");
        AddRedcap(TwilightMonsters.RedcapSapper, "redcapsapper");
        MobRendering.Add(TwilightMonsters.Wraith, dispatcher => new WraithRenderer(dispatcher, Shadow));
        MobRendering.Add(TwilightMonsters.MosquitoSwarm, dispatcher => new MosquitoSwarmRenderer(dispatcher));
        MobRendering.Add(TwilightMonsters.MazeSlime, dispatcher => new MazeSlimeRenderer(dispatcher));
        AddWolves();
        EntityRendererRegistry.Instance.Register(TwilightProjectiles.NatureBoltType,
            (dispatcher, context) => new ThrownItemRenderer(dispatcher, Items.WheatSeeds));
    }

    private static void AddWolves()
    {
        var calm = new ResourceLocation(TextureName.MobWolf);
        var angry = new ResourceLocation(TextureName.MobWolfAngry);
        ResourceLocation mist = MobTextures.Find("mistwolf");
        ResourceLocation winter = MobTextures.Find("winterwolf");
        MobRendering.Add(TwilightMonsters.HostileWolf,
            dispatcher => new HostileWolfRenderer(dispatcher, Shadow, calm, angry, 1.0f));
        MobRendering.Add(TwilightMonsters.MistWolf,
            dispatcher => new MistWolfRenderer(dispatcher, 1.0f, mist, LargeWolf));
        MobRendering.Add(TwilightMonsters.WinterWolf,
            dispatcher => new HostileWolfRenderer(dispatcher, 1.0f, winter, winter, LargeWolf));
    }

    private static void AddSpider(MobKind kind, float shadow, string texture, float size) => MobRendering.Add(kind,
        dispatcher => new ForestSpiderRenderer(dispatcher, shadow, texture, size));

    private static void AddRedcap(MobKind kind, string texture) => MobRendering.Add(kind, dispatcher =>
        new ForestHumanoidRenderer(dispatcher, new ShapeHumanoidModel("redcap"), SmallShadow, texture).WearArmour());

    private static void AddHumanoid(MobKind kind, Func<HumanoidModel> model, float shadow, string texture) =>
        MobRendering.Add(kind, dispatcher => new ForestHumanoidRenderer(dispatcher, model(), shadow, texture));
}

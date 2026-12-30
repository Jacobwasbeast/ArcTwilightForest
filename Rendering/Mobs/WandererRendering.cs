using Arc.Api.Client.Rendering;
using ArcTwilightForest.Mobs.Monsters.Castle;
using ArcTwilightForest.Mobs.Monsters.Giants;
using ArcTwilightForest.Mobs.Monsters.Rising;
using ArcTwilightForest.Mobs.Monsters.Tome;
using ArcTwilightForest.Projectiles;
using ArcTwilightForest.Rendering.Annihilation;
using ArcTwilightForest.Rendering.Mobs.Castle;
using ArcTwilightForest.Rendering.Mobs.Giants;
using ArcTwilightForest.Rendering.Mobs.Rising;
using ArcTwilightForest.Rendering.Mobs.Tome;
using ArcTwilightForest.Rendering.Shapes;
using ConsolesForever.Client.Renderer.Entities.Projectiles;
using ConsolesForever.Items;

namespace ArcTwilightForest.Rendering.Mobs;

internal static class WandererRendering
{
    private const float CubeShadow = 1.0f;
    private const float RovingSize = 2.0f;
    private const float RovingLift = 1.5f;

    internal static void Register()
    {
        MobRendering.Add(TomeMonsters.DeathTome, dispatcher => new DeathTomeRenderer(dispatcher));
        MobRendering.Add(GiantMonsters.Miner, dispatcher => new GiantRenderer(dispatcher));
        MobRendering.Add(GiantMonsters.Armored, dispatcher => new GiantRenderer(dispatcher));
        MobRendering.Add(GraveMonsters.RisingZombie, dispatcher => new RisingZombieRenderer(dispatcher));
        MobRendering.Add(CastleMonsters.Adherent, dispatcher => new AdherentRenderer(dispatcher));
        MobRendering.Add(CastleMonsters.HarbingerCube, dispatcher => new ForestMobRenderer(dispatcher,
            new FourLeggedModel("harbinger_cube", null), CubeShadow, new MobTextures("apocalypse2")));
        MobRendering.Add(CastleMonsters.RovingCube, dispatcher => new CubeRenderer(dispatcher, RovingSize, RovingLift));
        EntityRendererRegistry.Instance.Register(TwilightProjectiles.TomeBoltType,
            (dispatcher, context) => new ThrownItemRenderer(dispatcher, Items.Paper));
    }
}

using Arc;
using Arc.Api.Client.Screen;
using Arc.Api.Resource;
using ArcTwilightForest.Notices;
using ArcTwilightForest.Rendering;
using ArcTwilightForest.Rendering.Armour;
using ArcTwilightForest.Rendering.Aurora;
using ArcTwilightForest.Rendering.Braziers;
using ArcTwilightForest.Rendering.Candles;
using ArcTwilightForest.Rendering.Caskets;
using ArcTwilightForest.Rendering.Charms;
using ArcTwilightForest.Rendering.Cloth;
using ArcTwilightForest.Rendering.Critters;
using ArcTwilightForest.Rendering.Flasks;
using ArcTwilightForest.Rendering.Jars;
using ArcTwilightForest.Rendering.MagicWood;
using ArcTwilightForest.Rendering.Mobs;
using ArcTwilightForest.Rendering.Mobs.Bosses;
using ArcTwilightForest.Rendering.Mobs.Ice;
using ArcTwilightForest.Rendering.Mobs.Tower;
using ArcTwilightForest.Rendering.Paintings;
using ArcTwilightForest.Rendering.Particles;
using ArcTwilightForest.Rendering.Progression;
using ArcTwilightForest.Rendering.Projectiles;
using ArcTwilightForest.Rendering.Prospecting;
using ArcTwilightForest.Rendering.Racks;
using ArcTwilightForest.Rendering.Scepters;
using ArcTwilightForest.Rendering.Shields;
using ArcTwilightForest.Rendering.Sky;
using ArcTwilightForest.Rendering.Threads;
using ArcTwilightForest.Rendering.Travellers;
using ArcTwilightForest.Rendering.Trinkets;
using ArcTwilightForest.Rendering.Trophies;
using ArcTwilightForest.Rendering.Weather;
using ArcTwilightForest.Rendering.Woods;
using ArcTwilightForest.Screens;
using ArcTwilightForest.Uncrafting;

namespace ArcTwilightForest;

public sealed class TwilightForestClient : IClientModInitializer
{
    public void OnInitializeClient()
    {
        TwilightModels.Register();
        BlockLayers.Register();
        RuneTints.Register();
        LeafTints.Register();
        LayerTints.Register();
        AuroraTints.Register();
        JetTints.Register();
        FieldTints.Register();
        ItemLayers.Register();
        PulledItems.Register();
        ZoomedIcons.Register();
        ClientNotices.Register();
        ResourceManagerHelper.Get(ResourceType.ClientResources).RegisterReloadListener(new FeatTexts());
        CritterRendering.Register();
        WornCicadaSong.Register();
        JarRendering.Register();
        CandleRendering.Register();
        BrazierRenderer.Register();
        WoodRendering.Register();
        BiomeChangeView.Register();
        ThreadSight.Register();
        ArmourRendering.Register();
        CasketRendering.Register();
        CharmOrbits.Register();
        ProjectileRendering.Register();
        ScepterRendering.Register();
        MobRendering.Register();
        MonsterRendering.Register();
        LairRendering.Register();
        BossRendering.Register();
        TrophyRendering.Register();
        IceRendering.Register();
        TowerRendering.Register();
        WandererRendering.Register();
        MagicPaintingRenderer.Register();
        DryingRackRenderer.Register();
        ScreenRegistry.Register(TwilightUncrafting.MenuType,
            (menu, inventory, title) => new UncraftingScreen(menu, inventory, title));
        ShieldRendering.Register();
        TravellersRendering.Register();
        FlaskRendering.Register();
        OreMeterView.Register();
        FanGustView.Register();
        ShroudTooltip.Register();
        UnfinishedTooltip.Register();
        TwilightParticles.Register();
        CloudWeatherRenderer.Register();
        LockedWeather.Register();
        AuroraRendering.Register();
        GuardGlowView.Register();
        LockPopup.Register();
    }
}

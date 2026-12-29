using Arc;
using ArcTwilightForest.Banisters;
using ArcTwilightForest.Beanstalk;
using ArcTwilightForest.Bows;
using ArcTwilightForest.Building;
using ArcTwilightForest.Bushes;
using ArcTwilightForest.Caskets;
using ArcTwilightForest.Castle;
using ArcTwilightForest.Charms;
using ArcTwilightForest.Cloth;
using ArcTwilightForest.Clouds;
using ArcTwilightForest.Critters;
using ArcTwilightForest.Enchanting;
using ArcTwilightForest.Experiments;
using ArcTwilightForest.Fields;
using ArcTwilightForest.Flasks;
using ArcTwilightForest.Food;
using ArcTwilightForest.Frost;
using ArcTwilightForest.Gear;
using ArcTwilightForest.Giants;
using ArcTwilightForest.HollowLogs;
using ArcTwilightForest.Ironwork;
using ArcTwilightForest.Jars;
using ArcTwilightForest.Jets;
using ArcTwilightForest.MagicWood;
using ArcTwilightForest.Magnets;
using ArcTwilightForest.Maps;
using ArcTwilightForest.Materials;
using ArcTwilightForest.Miniatures;
using ArcTwilightForest.Mushrooms;
using ArcTwilightForest.Plants;
using ArcTwilightForest.Portals;
using ArcTwilightForest.Projectiles;
using ArcTwilightForest.Prospecting;
using ArcTwilightForest.Reactor;
using ArcTwilightForest.Ropes;
using ArcTwilightForest.Scepters;
using ArcTwilightForest.Sounds;
using ArcTwilightForest.Terrain;
using ArcTwilightForest.Thorns;
using ArcTwilightForest.Tower;
using ArcTwilightForest.Trees;
using ArcTwilightForest.Trinkets;
using ArcTwilightForest.Woods;

namespace ArcTwilightForest;

public sealed class TwilightForestMod : IModInitializer
{
    internal const string Id = "twilightforest";

    public void OnInitialize()
    {
        TwilightSounds.Register();
        TwilightWoods.Register();
        TwilightTrees.Register();
        TwilightPlants.Register();
        TwilightMagicWood.Register();
        TwilightMushrooms.Register();
        TwilightBushes.Register();
        TwilightCritters.Register();
        TwilightJars.Register();
        TwilightMasonry.Register();
        TwilightBanisters.Register();
        TwilightHollowLogs.Register();
        TwilightIronwork.Register();
        TwilightRopes.Register();
        TwilightClouds.Register();
        TwilightDevices.Register();
        TwilightReactor.Register();
        TwilightJets.Register();
        TwilightCastle.Register();
        TwilightFields.Register();
        TwilightGiants.Register();
        TwilightExperiments.Register();
        TwilightBeanstalk.Register();
        TwilightMiniatures.Register();
        TwilightThorns.Register();
        TwilightMaterials.Register();
        TwilightMagnets.Register();
        TwilightFrost.Register();
        TwilightEnchantments.Register();
        TwilightGear.Register();
        TwilightProjectiles.Register();
        TwilightBows.Register();
        TwilightScepters.Register();
        TwilightTrinkets.Register();
        TwilightCloth.Register();
        TwilightMaps.Register();
        TwilightFlasks.Register();
        TwilightProspecting.Register();
        TwilightFood.Register();
        TwilightCharms.Register();
        TwilightCaskets.Register();
        TwilightShelves.Register();
        TwilightWorld.Register();
        TwilightPortals.Register();
    }
}

using Arc;
using ArcTwilightForest.Banisters;
using ArcTwilightForest.Building;
using ArcTwilightForest.Bushes;
using ArcTwilightForest.Clouds;
using ArcTwilightForest.Critters;
using ArcTwilightForest.HollowLogs;
using ArcTwilightForest.Ironwork;
using ArcTwilightForest.Jars;
using ArcTwilightForest.MagicWood;
using ArcTwilightForest.Magnets;
using ArcTwilightForest.Materials;
using ArcTwilightForest.Mushrooms;
using ArcTwilightForest.Plants;
using ArcTwilightForest.Ropes;
using ArcTwilightForest.Sounds;
using ArcTwilightForest.Thorns;
using ArcTwilightForest.Trees;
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
        TwilightThorns.Register();
        TwilightMaterials.Register();
        TwilightMagnets.Register();
        TwilightShelves.Register();
    }
}

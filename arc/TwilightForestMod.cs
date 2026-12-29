using Arc;
using ArcTwilightForest.Building;
using ArcTwilightForest.Bushes;
using ArcTwilightForest.Critters;
using ArcTwilightForest.Jars;
using ArcTwilightForest.MagicWood;
using ArcTwilightForest.Magnets;
using ArcTwilightForest.Materials;
using ArcTwilightForest.Mushrooms;
using ArcTwilightForest.Plants;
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
        TwilightThorns.Register();
        TwilightMaterials.Register();
        TwilightMagnets.Register();
        TwilightShelves.Register();
    }
}

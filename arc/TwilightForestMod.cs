using Arc;
using ArcTwilightForest.Building;
using ArcTwilightForest.Bushes;
using ArcTwilightForest.Materials;
using ArcTwilightForest.Mushrooms;
using ArcTwilightForest.Plants;
using ArcTwilightForest.Thorns;
using ArcTwilightForest.Trees;
using ArcTwilightForest.Woods;

namespace ArcTwilightForest;

public sealed class TwilightForestMod : IModInitializer
{
    internal const string Id = "twilightforest";

    public void OnInitialize()
    {
        TwilightWoods.Register();
        TwilightTrees.Register();
        TwilightPlants.Register();
        TwilightMushrooms.Register();
        TwilightBushes.Register();
        TwilightMasonry.Register();
        TwilightThorns.Register();
        TwilightMaterials.Register();
        TwilightShelves.Register();
    }
}

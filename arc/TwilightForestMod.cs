using Arc;
using ArcTwilightForest.Building;
using ArcTwilightForest.Materials;
using ArcTwilightForest.Woods;

namespace ArcTwilightForest;

public sealed class TwilightForestMod : IModInitializer
{
    internal const string Id = "twilightforest";

    public void OnInitialize()
    {
        TwilightWoods.Register();
        TwilightMasonry.Register();
        TwilightMaterials.Register();
        TwilightShelves.Register();
    }
}

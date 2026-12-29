using ArcTwilightForest.Materials;
using ArcTwilightForest.Plants;
using ConsolesForever.Items;

namespace ArcTwilightForest.Rendering;

internal static class ItemLayers
{
    internal static void Register()
    {
        LayeredItemIcons.Register(Item.ByBlock(TwilightPlants.Mushgloom), "block/mushgloom", "block/mushgloom_head");
        LayeredItemIcons.Register(TwilightMaterials.BorerEssence, "item/borer_essence",
            "item/borer_essence_particles");
    }
}

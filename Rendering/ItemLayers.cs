using Arc.Api.Client.Rendering;
using Arc.Api.Registries;
using ArcTwilightForest.Bows;
using ArcTwilightForest.Gear;
using ArcTwilightForest.Mushrooms;
using ConsolesForever.Items;

namespace ArcTwilightForest.Rendering;

internal static class ItemLayers
{
    private const string Textures = TwilightForestMod.Id + ":item/";
    private const string Bowl = "minecraft:item/bowl";
    private const int NoTint = -1;

    internal static void Register()
    {
        LayeredItemIcons.Register(Item.ByBlock(TwilightMushrooms.Mushgloom),
            TwilightForestMod.Id + ":block/mushgloom", TwilightForestMod.Id + ":block/mushgloom_head");
        Register("borer_essence", Textures + "borer_essence", "borer_essence_particles");
        Register("exanimate_essence", Textures + "exanimate_powder", "exanimate_flames");
        Register("ice_sword", Textures + "ice_sword_solid", "ice_sword_clear");
        Register("glass_sword", Textures + "glass_sword_solid", "glass_sword_clear");
        PulledLayerIcons.Register(TwilightBows.Ice, Textures + "ice_bow_solid", Textures + "ice_bow_clear");
        Register("berry_medley", Bowl, "berry_medley");
        Register("moss_soup", Bowl, "moss_soup");
        foreach (string piece in new[] { "helmet", "chestplate", "leggings", "boots" })
        {
            string name = "arctic_" + piece;
            Register(name, Textures + name, name + "_0");
            ColorProviderRegistry.Item.Register(
                (stack, layer) => layer > 0 ? NoTint : ((ArcticArmourItem)stack.GetItem()).GetColor(stack), Find(name));
        }
    }

    private static void Register(string name, string lower, string upper) =>
        LayeredItemIcons.Register(Find(name), lower, Textures + upper);

    private static Item Find(string name) => Registry.Items.Get(TwilightRegistry.Id(name));
}

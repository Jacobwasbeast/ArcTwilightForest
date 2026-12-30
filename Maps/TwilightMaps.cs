using Arc.Api.Recipes;
using Arc.Api.Registries;
using ConsolesForever.Items;

namespace ArcTwilightForest.Maps;

internal static class TwilightMaps
{
    internal static MagicMapItem MagicMap { get; private set; }
    internal static MazeMapItem MazeMap { get; private set; }
    internal static MazeMapItem OreMap { get; private set; }

    internal static void Register()
    {
        MagicMap = new MagicMapItem();
        MazeMap = new MazeMapItem(false);
        OreMap = new MazeMapItem(true);
        Item blankMagicMap = TwilightRegistry.AddItem("magic_map", new BlankMagicMapItem(), TwilightShelves.Items);
        Item blankMazeMap = TwilightRegistry.AddItem("maze_map", new BlankMazeMapItem(false), TwilightShelves.Items);
        TwilightRegistry.AddItem("ore_map", new BlankMazeMapItem(true), TwilightShelves.Items);
        Registry.Register(Registry.Items, TwilightForestMod.Id + ":filled_magic_map", MagicMap);
        Registry.Register(Registry.Items, TwilightForestMod.Id + ":filled_maze_map", MazeMap);
        Registry.Register(Registry.Items, TwilightForestMod.Id + ":filled_ore_map", OreMap);
        CraftingRecipeTypeRegistry.Register(TwilightRegistry.Id("magic_map_cloning_recipe"),
            json => new MapCopyRecipe(MagicMap, blankMagicMap));
        CraftingRecipeTypeRegistry.Register(TwilightRegistry.Id("maze_map_cloning_recipe"),
            json => new MapCopyRecipe(MazeMap, blankMazeMap));
    }

    internal static bool ShowAsMap(ItemInstance stack, ref Item shown)
    {
        if (stack.GetItem() is not ForestMapItem)
            return true;
        shown = Items.FilledMap;
        return false;
    }
}

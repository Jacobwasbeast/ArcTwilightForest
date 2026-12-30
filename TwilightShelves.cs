using ArcTwilightForest.Building;
using ArcTwilightForest.Gear;
using ArcTwilightForest.Materials;
using ArcTwilightForest.Plants;
using ArcTwilightForest.Shelves;
using ConsolesForever.Items;

namespace ArcTwilightForest;

internal static class TwilightShelves
{
    internal static TwilightShelf Blocks { get; } = new("blocks", ShelfOrder.Blocks);
    internal static TwilightShelf Items { get; } = new("items", ShelfOrder.Items);
    internal static TwilightShelf Equipment { get; } = new("equipment", ShelfOrder.Equipment);
    internal static TwilightShelf Food { get; } = new("food", ShelfOrder.Food);

    internal static void Register()
    {
        Blocks.Register(() => new ItemInstance(TwilightRegistry.FindItem("naga_courtyard_miniature_structure")));
        Items.Register(() => new ItemInstance(TwilightRegistry.FindItem("twilight_portal_miniature_structure")));
        Equipment.Register(() => new ItemInstance(TwilightGear.KnightmetalPickaxe));
        Food.Register(() => new ItemInstance(TwilightRegistry.FindItem("cooked_meef")));
    }
}

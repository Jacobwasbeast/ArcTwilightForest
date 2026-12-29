using ArcTwilightForest.Building;
using ArcTwilightForest.Gear;
using ArcTwilightForest.Materials;
using ArcTwilightForest.Plants;
using ConsolesForever.Items;

namespace ArcTwilightForest;

internal static class TwilightShelves
{
    internal static TwilightShelf Blocks { get; } = new("blocks");
    internal static TwilightShelf Items { get; } = new("items");
    internal static TwilightShelf Equipment { get; } = new("equipment");
    internal static TwilightShelf Food { get; } = new("food");

    internal static void Register()
    {
        Blocks.Register(() => new ItemInstance(TwilightMasonry.CastleBrick));
        Items.Register(() => new ItemInstance(TwilightMaterials.NagaScale));
        Equipment.Register(() => new ItemInstance(TwilightGear.KnightmetalPickaxe));
        Food.Register(() => new ItemInstance(TwilightPlants.Torchberries));
    }
}

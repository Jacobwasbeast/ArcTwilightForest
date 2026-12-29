using ArcTwilightForest.Building;
using ArcTwilightForest.Materials;
using ConsolesForever.Items;

namespace ArcTwilightForest;

internal static class TwilightShelves
{
    internal static TwilightShelf Blocks { get; } = new("blocks");
    internal static TwilightShelf Items { get; } = new("items");

    internal static void Register()
    {
        Blocks.Register(() => new ItemInstance(TwilightMasonry.CastleBrick));
        Items.Register(() => new ItemInstance(TwilightMaterials.NagaScale));
    }
}

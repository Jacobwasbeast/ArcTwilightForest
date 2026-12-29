using ConsolesForever.Items;

namespace ArcTwilightForest.Magnets;

internal static class TwilightMagnets
{
    internal static Item OreMagnet { get; private set; }

    internal static void Register()
    {
        OreMagnet = TwilightRegistry.AddItem("ore_magnet", new OreMagnetItem(), TwilightShelves.Equipment);
    }
}

using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.Dispensing;
using ConsolesForever.Items;

namespace ArcTwilightForest.Gear;

internal static class HeadwearDispensing
{
    internal static void Register(Item item) =>
        DispenserBlock.DispenserRegistry.Add(item, new ArmorDispenseItemBehavior());
}

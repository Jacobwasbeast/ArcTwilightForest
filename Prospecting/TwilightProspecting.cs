using ConsolesForever.Items;

namespace ArcTwilightForest.Prospecting;

internal static class TwilightProspecting
{
    internal static Item OreMeter { get; private set; }

    internal static void Register()
    {
        OreMeter = TwilightRegistry.AddItem("ore_meter", new OreMeterItem(), TwilightShelves.Equipment);
        MeterWipe.Register();
    }
}

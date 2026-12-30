using ArcTwilightForest.Combat;
using ArcTwilightForest.Gear;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Items;

namespace ArcTwilightForest.Trinkets;

internal static class TwilightTrinkets
{
    internal static Item Horn { get; private set; }

    internal static void Register()
    {
        Item fan = Add("peacock_feather_fan", new PeacockFanItem());
        Horn = Add("crumble_horn", new CrumbleHornItem());
        Item powder = TwilightRegistry.AddItem("transformation_powder", new TransformationPowderItem(),
            TwilightShelves.Items);
        Add("lamp_of_cinders", new LampOfCindersItem());
        Add("pocket_watch", new PocketWatchItem());
        Add("moon_dial", new MoonDialItem());
        DispenserBlock.DispenserRegistry.Add(fan, new FanDispensing());
        DispenserBlock.DispenserRegistry.Add(Horn, new HornDispensing());
        DispenserBlock.DispenserRegistry.Add(powder, new PowderDispensing());
        Crumbling.Register();
        Transformations.Register();
        FeatherFall.Register();
    }

    private static Item Add(string name, Item item) =>
        TwilightRegistry.AddItem(name, item, TwilightShelves.Equipment);
}

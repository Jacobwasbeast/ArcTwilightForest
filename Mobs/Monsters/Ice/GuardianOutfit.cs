using ConsolesForever.Items;

namespace ArcTwilightForest.Mobs.Monsters.Ice;

internal sealed class GuardianOutfit
{
    internal GuardianOutfit(string sword, string armour)
    {
        Sword = TwilightRegistry.FindItem(sword + "_sword");
        Chestplate = TwilightRegistry.FindItem(armour + "_chestplate");
        Helmet = TwilightRegistry.FindItem(armour + "_helmet");
    }

    internal Item Sword { get; }
    internal Item Chestplate { get; }
    internal Item Helmet { get; }
}

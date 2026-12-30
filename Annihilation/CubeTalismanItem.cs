using ArcTwilightForest.Gear;
using ConsolesForever.Items;

namespace ArcTwilightForest.Annihilation;

public sealed class CubeTalismanItem : Item
{
    public override Rarity GetRarity(ItemInstance itemInstance) => GearTraits.Uncommon.RarityOf(itemInstance);
}

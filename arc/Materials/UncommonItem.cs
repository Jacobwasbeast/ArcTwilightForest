using ConsolesForever.Items;

namespace ArcTwilightForest.Materials;

public sealed class UncommonItem : Item
{
    public override Rarity GetRarity(ItemInstance itemInstance) => Rarity.Uncommon;
}

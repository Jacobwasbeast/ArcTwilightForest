using ConsolesForever.Items;

namespace ArcTwilightForest.Materials;

public class UncommonItem : Item
{
    public override Rarity GetRarity(ItemInstance itemInstance) => Rarity.Uncommon;
}

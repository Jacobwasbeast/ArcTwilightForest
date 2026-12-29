using ConsolesForever.Blocks;
using ConsolesForever.Items;

namespace ArcTwilightForest.Materials;

public sealed class UncommonBlockItem : BlockItem
{
    internal UncommonBlockItem(Block block) : base(block)
    {
    }

    public override Rarity GetRarity(ItemInstance itemInstance) => Rarity.Uncommon;
}

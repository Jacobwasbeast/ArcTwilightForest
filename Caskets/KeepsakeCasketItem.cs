using ConsolesForever.Blocks;
using ConsolesForever.Items;

namespace ArcTwilightForest.Caskets;

public sealed class KeepsakeCasketItem : BlockItem
{
    private const string Chipped = "block.twilightforest.chipped_keepsake_casket";
    private const string Damaged = "block.twilightforest.damaged_keepsake_casket";

    internal KeepsakeCasketItem(Block block) : base(block)
    {
    }

    public override Rarity GetRarity(ItemInstance itemInstance) => Rarity.Uncommon;

    public override string GetDescriptionId(ItemInstance itemInstance)
    {
        return KeepsakeCasketBlock.GetWear(itemInstance) switch
        {
            0 => base.GetDescriptionId(itemInstance),
            1 => Chipped,
            _ => Damaged
        };
    }
}

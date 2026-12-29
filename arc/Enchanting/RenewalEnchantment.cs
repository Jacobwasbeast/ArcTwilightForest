using ArcTwilightForest.Scepters;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Items.Enchantments;
using ConsolesForever.Items.Enchantments.Categories;

namespace ArcTwilightForest.Enchanting;

public sealed class RenewalEnchantment : Enchantment
{
    private const int LeastCost = 5;
    private const int MostCost = 20;

    private static readonly EquipmentSlot[] s_held = { EquipmentSlot.Mainhand, EquipmentSlot.Offhand };

    internal RenewalEnchantment() : base(Rarity.Epic, EnchantmentCategory.Breakable, s_held)
    {
    }

    internal static bool IsOn(ItemInstance scepter) =>
        EnchantmentHelper.GetItemEnchantmentLevel(TwilightEnchantments.Renewal, scepter) > 0;

    public override int GetMinCost(int level) => LeastCost;

    public override int GetMaxCost(int level) => MostCost;

    public override bool CanEnchant(ItemInstance itemInstance) => itemInstance.GetItem() is ScepterItem;
}

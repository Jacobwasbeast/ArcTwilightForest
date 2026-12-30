using ArcTwilightForest.Projectiles;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Items.Enchantments;
using ConsolesForever.Items.Enchantments.Categories;

namespace ArcTwilightForest.Enchanting;

public sealed class DestructionEnchantment : Enchantment
{
    private const int HighestLevel = 3;
    private const int CostPerLevel = 9;
    private const int LeastCost = 5;
    private const int CostRange = 15;
    private const float WeakeningPerLevel = 1.5f;

    private static readonly EquipmentSlot[] s_held = { EquipmentSlot.Mainhand };

    internal DestructionEnchantment() : base(Rarity.Epic, EnchantmentCategory.Digger, s_held)
    {
    }

    internal static int GetLevel(ItemInstance stack) =>
        EnchantmentHelper.GetItemEnchantmentLevel(TwilightEnchantments.Destruction, stack);

    internal static float GetWeakening(ItemInstance stack) => GetLevel(stack) * WeakeningPerLevel;

    public override int GetMaxLevel() => HighestLevel;

    public override int GetMinCost(int level) => LeastCost + (level - 1) * CostPerLevel;

    public override int GetMaxCost(int level) => GetMinCost(level) + CostRange;

    public override bool CanEnchant(ItemInstance itemInstance) => itemInstance.GetItem() is ChainBlockItem;
}

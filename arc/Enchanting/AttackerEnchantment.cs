using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Items.Combat;
using ConsolesForever.Items.Enchantments;
using ConsolesForever.Items.Enchantments.Categories;

namespace ArcTwilightForest.Enchanting;

public abstract class AttackerEnchantment : Enchantment
{
    private const int HighestLevel = 3;
    private const int CostPerLevel = 9;
    private const int LeastCost = 5;
    private const int CostRange = 15;
    private const int Wear = 2;
    private const float ChancePerLevel = 0.15f;

    private static readonly EquipmentSlot[] s_worn =
    {
        EquipmentSlot.Head, EquipmentSlot.Chest, EquipmentSlot.Legs, EquipmentSlot.Feet
    };

    protected AttackerEnchantment() : base(Rarity.Epic, EnchantmentCategory.ArmorChest, s_worn)
    {
    }

    public override int GetMaxLevel() => HighestLevel;

    public override int GetMinCost(int level) => LeastCost + (level - 1) * CostPerLevel;

    public override int GetMaxCost(int level) => GetMinCost(level) + CostRange;

    public override bool CanEnchant(ItemInstance itemInstance) =>
        itemInstance.GetItem() is ArmorItem || base.CanEnchant(itemInstance);

    public override bool CheckCompatibility(Enchantment other) =>
        other is not AttackerEnchantment && other != ConsolesForever.Items.Enchantments.Enchantments.Thorns;

    public override void DoPostHurt(LivingEntity target, Entity attacker, int level)
    {
        if (target.Level.IsClientSide || attacker is not LivingEntity foe ||
            target.Level.Random.NextFloat() >= level * ChancePerLevel)
            return;
        Punish(foe, level);
        ItemInstance worn = EnchantmentHelper.GetRandomItemWith(this, target);
        if (!worn.IsEmpty())
            worn.HurtAndBreak(Wear, target);
    }

    protected abstract void Punish(LivingEntity attacker, int level);
}

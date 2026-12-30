using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcTwilightForest.Gear;

public sealed class FieryPickaxeItem : ForestPickaxeItem, IStrikingItem
{
    internal FieryPickaxeItem(GearTraits traits) : base(GearMetal.Fiery, traits)
    {
    }

    public override bool HurtEnemy(ItemInstance itemInstance, LivingEntity target, LivingEntity attacker)
    {
        FieryStrike.Burn(target);
        return base.HurtEnemy(itemInstance, target, attacker);
    }

    float IStrikingItem.Strengthen(LivingEntity attacker, LivingEntity target, float damage)
    {
        FieryStrike.Heat(target);
        return damage;
    }
}

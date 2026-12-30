using ArcTwilightForest.Frost;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcTwilightForest.Gear;

public sealed class IceSwordItem : ForestSwordItem
{
    private const int ChillTicks = 200;
    private const int ChillLevel = 2;

    internal IceSwordItem() : base(GearMetal.Ice, GearTraits.Plain)
    {
    }

    public override bool HurtEnemy(ItemInstance itemInstance, LivingEntity target, LivingEntity attacker)
    {
        Chill.Apply(target, ChillTicks, ChillLevel);
        Chill.ShowSnow(target);
        return base.HurtEnemy(itemInstance, target, attacker);
    }
}

using ConsolesForever.Entities;

namespace ArcTwilightForest.Gear;

public sealed class KnightmetalSwordItem : ForestSwordItem, IStrikingItem
{
    internal KnightmetalSwordItem(GearTraits traits) : base(GearMetal.Knightmetal, traits)
    {
    }

    float IStrikingItem.Strengthen(LivingEntity attacker, LivingEntity target, float damage) =>
        KnightmetalStrike.AgainstArmour(target, damage);
}

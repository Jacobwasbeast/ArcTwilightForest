using ConsolesForever.Entities;

namespace ArcTwilightForest.Gear;

public sealed class KnightmetalPickaxeItem : ForestPickaxeItem, IStrikingItem
{
    internal KnightmetalPickaxeItem(GearTraits traits) : base(GearMetal.Knightmetal, traits)
    {
    }

    float IStrikingItem.Strengthen(LivingEntity attacker, LivingEntity target, float damage) =>
        KnightmetalStrike.AgainstArmour(target, damage);
}

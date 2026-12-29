using ConsolesForever.Entities;

namespace ArcTwilightForest.Gear;

public sealed class KnightmetalAxeItem : ForestAxeItem, IStrikingItem
{
    private const float Swing = -3.0f;

    internal KnightmetalAxeItem(GearTraits traits) : base(GearMetal.Knightmetal, traits, Swing)
    {
    }

    float IStrikingItem.Strengthen(LivingEntity attacker, LivingEntity target, float damage) =>
        KnightmetalStrike.AgainstSkin(target, damage);
}

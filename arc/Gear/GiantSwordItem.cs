using System.Collections.Generic;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Attributes;

namespace ArcTwilightForest.Gear;

public sealed class GiantSwordItem : ForestSwordItem
{
    private const float Damage = 10.0f;

    internal GiantSwordItem(GearTraits traits) : base(GearMetal.Giant, traits)
    {
        AttackDamage = Damage + GearMetal.Giant.Tier.AttackDamageBonus;
    }

    public override Dictionary<AttributeId, AttributeModifier> GetDefaultAttributeModifiers(EquipmentSlot slot)
    {
        Dictionary<AttributeId, AttributeModifier> modifiers = base.GetDefaultAttributeModifiers(slot);
        if (slot == EquipmentSlot.Mainhand)
            GiantReach.Add(modifiers);
        return modifiers;
    }
}

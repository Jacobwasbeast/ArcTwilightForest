using System.Collections.Generic;
using ArcTwilightForest.Giants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Attributes;
using ConsolesForever.Items;

namespace ArcTwilightForest.Gear;

public sealed class GiantPickaxeItem : ForestPickaxeItem
{
    private const float Damage = 8.0f;
    private const float GiantSpeed = 64.0f;

    internal GiantPickaxeItem(GearTraits traits) : base(GearMetal.Giant, traits)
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

    public override float GetDestroySpeed(ItemInstance itemInstance, BlockState state)
    {
        float speed = base.GetDestroySpeed(itemInstance, state);
        if (state.GetBlock() == TwilightGiants.Obsidian)
            speed *= GiantSpeed;
        return state.GetBlock() is GiantBlock ? speed * GiantSpeed : speed;
    }
}

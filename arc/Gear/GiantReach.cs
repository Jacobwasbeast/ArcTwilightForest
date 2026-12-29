using System.Collections.Generic;
using Arc.Api.Entity;
using Arc.Api.Util;
using ConsolesForever.Entities.Attributes;
using ConsolesForever.Entities.Mobs;

namespace ArcTwilightForest.Gear;

internal static class GiantReach
{
    private const double Extra = 2.5;
    private const double Swing = -3.5;

    private static readonly ModifierId s_blocks =
        AttributeModifierIds.Get(new Identifier(TwilightForestMod.Id + ":reach_modifier"));

    private static readonly ModifierId s_entities =
        AttributeModifierIds.Get(new Identifier(TwilightForestMod.Id + ":range_modifier"));

    internal static void Add(Dictionary<AttributeId, AttributeModifier> modifiers)
    {
        modifiers[SharedMonsterAttributes.AttackSpeed.GetId()] =
            new AttributeModifier(ModifierId.BaseAttackSpeed, Swing, 0);
        modifiers[SharedMonsterAttributes.BlockReach.GetId()] = new AttributeModifier(s_blocks, Extra, 0);
        modifiers[SharedMonsterAttributes.EntityReach.GetId()] = new AttributeModifier(s_entities, Extra, 0);
    }
}

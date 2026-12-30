using System.Collections.Generic;
using Arc.Api.Entity;
using Arc.Api.Util;
using ArcTwilightForest.Materials;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Attributes;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Scepters;

public sealed class MysticCrownItem : UncommonItem
{
    private const float Protection = 2.0f;

    internal MysticCrownItem() => SetMaxStackSize(1);

    internal static bool IsWornBy(LivingEntity wearer) =>
        wearer.GetItemSlot(EquipmentSlot.Head).GetItem() is MysticCrownItem;

    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData) => StringId.TooltipsUse;

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (!player.GetItemSlot(EquipmentSlot.Head).IsEmpty())
            return new InteractionResultHolder(InteractionResult.Fail, held);
        player.SetItemSlot(EquipmentSlot.Head, held.Copy());
        held.SetCount(0);
        return new InteractionResultHolder(InteractionResult.Success, held);
    }

    public override Dictionary<AttributeId, AttributeModifier> GetDefaultAttributeModifiers(EquipmentSlot slot)
    {
        Dictionary<AttributeId, AttributeModifier> modifiers = base.GetDefaultAttributeModifiers(slot);
        if (slot == EquipmentSlot.Head)
            modifiers[SharedMonsterAttributes.Armor.GetId()] = new AttributeModifier(
                AttributeModifierIds.Get(new Identifier(TwilightForestMod.Id, "mystic_crown")), Protection, 0);
        return modifiers;
    }
}

using System;
using System.Collections.Generic;
using ArcTwilightForest.Gear;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Attributes;
using ConsolesForever.Items;

namespace ArcTwilightForest.Travellers;

public sealed class TravellersItem : ForestArmourItem
{
    private const int NoWear = 0;

    internal TravellersItem(EquipmentSlot slot, int upgradeRoom, string ability)
        : base(ArmourMetal.Travellers, slot, GearTraits.Plain)
    {
        UpgradeRoom = upgradeRoom;
        Ability = ability;
        if (upgradeRoom == 0)
            SetMaxDamage(NoWear);
    }

    internal int UpgradeRoom { get; }
    internal string Ability { get; }

    public override Dictionary<AttributeId, AttributeModifier> GetDefaultAttributeModifiers(EquipmentSlot slot) =>
        UpgradeRoom == 0
            ? new Dictionary<AttributeId, AttributeModifier>()
            : base.GetDefaultAttributeModifiers(slot);

    public override bool CanFitInsideContainerItems() => this != TravellersGear.Belt;

    internal static bool IsBroken(ItemInstance stack) =>
        stack.IsDamageableItem() && stack.AuxValue >= stack.GetMaxDamage() - 1;

    internal static bool IsWorn(LivingEntity wearer, Item item)
    {
        ItemInstance worn = wearer.GetItemSlot(((TravellersItem)item).Slot);
        return worn.GetItem() == item && !IsBroken(worn) && !Spectators.Has(wearer);
    }

    internal static int LimitWear(ItemInstance stack, int amount) =>
        Math.Min(amount, Math.Max(0, stack.GetMaxDamage() - 1 - stack.AuxValue));
}

using System;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcTwilightForest.Travellers;

internal static class Upgrades
{
    internal static Upgrade AutoRepair { get; } = new("auto_repair", null) { WorksWhenBroken = true };
    internal static Upgrade AquaticAgility { get; } = new("aquatic_agility", EquipmentSlot.Head);
    internal static Upgrade AllNightGoggles { get; } = new("all_night_goggles", EquipmentSlot.Head);
    internal static Upgrade ItemDisplay { get; } = new("item_display", EquipmentSlot.Head);
    internal static Upgrade RedThreadVision { get; } = new("red_thread_vision", EquipmentSlot.Head);
    internal static Upgrade Stealth { get; } = new("stealth", EquipmentSlot.Chest);
    internal static Upgrade ArrowMagnetism { get; } = new("arrow_magnetism", EquipmentSlot.Chest);
    internal static Upgrade EfficientEater { get; } = new("efficient_eater", EquipmentSlot.Chest);
    internal static Upgrade PerfectDodge { get; } = new("perfect_dodge", EquipmentSlot.Chest);
    internal static Upgrade Haste { get; } = new("haste", EquipmentSlot.Chest);
    internal static Upgrade GradualGlide { get; } = new("gradual_glide", EquipmentSlot.Legs);
    internal static Upgrade AgileRanger { get; } = new("agile_ranger", EquipmentSlot.Legs);
    internal static Upgrade DoubleJump { get; } = new("double_jump", EquipmentSlot.Legs);
    internal static Upgrade SideStep { get; } = new("side_step", EquipmentSlot.Legs);
    internal static Upgrade SwapHotbar { get; } = new("swap_hotbar", EquipmentSlot.Legs);
    internal static Upgrade StraightAhead { get; } = new("straight_ahead", EquipmentSlot.Feet);
    internal static Upgrade SlimySoles { get; } = new("slimy_soles", EquipmentSlot.Feet);
    internal static Upgrade Unrestrained { get; } = new("unrestrained", EquipmentSlot.Feet);
    internal static Upgrade WaterWalk { get; } = new("water_walk", EquipmentSlot.Feet);

    internal static Upgrade[] All { get; } =
    {
        AutoRepair, AquaticAgility, AllNightGoggles, ItemDisplay, RedThreadVision, Stealth, ArrowMagnetism,
        EfficientEater, PerfectDodge, Haste, GradualGlide, AgileRanger, DoubleJump, SideStep, SwapHotbar,
        StraightAhead, SlimySoles, Unrestrained, WaterWalk
    };

    internal static Upgrade Find(string name)
    {
        foreach (Upgrade upgrade in All)
            if (upgrade.Name == name)
                return upgrade;
        throw new FormatException("Unknown upgrade " + name);
    }

    internal static int Count(ItemInstance stack)
    {
        int count = 0;
        foreach (Upgrade upgrade in All)
            if (upgrade.IsOn(stack))
                ++count;
        return count;
    }
}

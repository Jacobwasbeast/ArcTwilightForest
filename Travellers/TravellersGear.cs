using System;
using Arc.Api.Enchanting;
using Arc.Api.Event.Lifecycle;
using Arc.Api.ObjectBuilder;
using Arc.Api.Recipes;
using Arc.Api.Util;
using ArcTwilightForest.Travellers.Moves;
using ArcTwilightForest.Travellers.Storage;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Server.Players;

namespace ArcTwilightForest.Travellers;

internal static class TravellersGear
{
    private const int UpgradeRoom = 3;

    internal static Item Goggles { get; private set; }
    internal static Item Vest { get; private set; }
    internal static Item Gloves { get; private set; }
    internal static Item Wings { get; private set; }
    internal static Item Belt { get; private set; }
    internal static Item Boots { get; private set; }

    internal static void Register()
    {
        Goggles = Add("goggles", EquipmentSlot.Head, UpgradeRoom, "zoom");
        Vest = Add("vest", EquipmentSlot.Chest, UpgradeRoom, "swift_swim");
        Wings = Add("wings", EquipmentSlot.Legs, UpgradeRoom, "high_jump");
        Boots = Add("boots", EquipmentSlot.Feet, UpgradeRoom, "step_up");
        Belt = Add("belt", EquipmentSlot.Legs, 0, "swap_hotbar_ability");
        Gloves = Add("gloves", EquipmentSlot.Chest, 0, null);
        AutoRepair.Register();
        StepUp.Register();
        PerfectDodge.Register();
        GearMoves.Register();
        GearButtons.Register();
        DisplayContents.Register();
        CraftingRecipeTypeRegistry.Register(TwilightRegistry.Id("shaped_upgrade"), ShapedUpgradeRecipe.Read);
        CraftingRecipeTypeRegistry.Register(TwilightRegistry.Id("shapeless_upgrade"), ShapelessUpgradeRecipe.Read);
        CraftingRecipeTypeRegistry.Register(TwilightRegistry.Id("vest_gloves"), VestGlovesRecipe.Read);
        EnchantmentEvents.AllowEnchanting.Register((enchantment, stack, context) =>
            stack.GetItem() is TravellersItem ? TriState.False : TriState.Default);
        ServerTickEvents.EndWorldTick.Register(level =>
        {
            foreach (ServerPlayer player in level.Players)
                Tick(player);
        });
    }

    private static void Tick(ServerPlayer player)
    {
        AutoRepair.Tick(player);
        StepUp.Tick(player);
        GearMoves.Tick(player);
        DisplayContents.Tick(player);
    }

    private static Item Add(string piece, EquipmentSlot slot, int upgradeRoom, string ability)
    {
        var item = new TravellersItem(slot, upgradeRoom, ability);
        return TwilightRegistry.AddItem("travellers_" + piece,
            new ArcItemSettings().CustomDamage(LimitWear).Apply(item), TwilightShelves.Equipment);
    }

    private static int LimitWear(ItemInstance stack, int amount, LivingEntity wearer, Action<LivingEntity> onBreak)
    {
        int wear = TravellersItem.LimitWear(stack, amount);
        if (wear == 0)
            return 0;
        AutoRepair.Delay(wearer);
        if (stack.AuxValue + wear >= stack.GetMaxDamage() - 1)
            onBreak(wearer);
        return wear;
    }
}

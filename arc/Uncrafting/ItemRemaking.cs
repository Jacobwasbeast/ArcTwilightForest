using System;
using System.Collections.Generic;
using Arc.Api.Tags;
using Arc.Api.Tool;
using ConsolesForever.Items;
using ConsolesForever.Items.Combat;
using ConsolesForever.Items.Enchantments;
using ConsolesForever.Items.Tools;

namespace ArcTwilightForest.Uncrafting;

internal static class ItemRemaking
{
    private static readonly Tag<Item>[] s_toolKinds =
    {
        ArcToolTags.Pickaxes, ArcToolTags.Axes, ArcToolTags.Shovels, ArcToolTags.Hoes, ArcToolTags.Swords
    };

    internal static bool CanKeepEnchantments(ItemInstance input, ItemInstance result) =>
        IsSameKind(input.GetItem(), result.GetItem()) && result.GetItem().IsEnchantable(result);

    internal static void KeepEnchantments(ItemInstance input, ItemInstance result)
    {
        var kept = new Dictionary<Enchantment, int>();
        foreach (KeyValuePair<Enchantment, int> old in EnchantmentHelper.GetEnchantments(input))
            if (old.Key.CanEnchant(result))
                kept[old.Key] = old.Value;
        foreach (KeyValuePair<Enchantment, int> added in EnchantmentHelper.GetEnchantments(result))
            kept[added.Key] = added.Value;
        EnchantmentHelper.SetEnchantments(kept, result);
    }

    internal static int GetCost(ItemInstance input, ItemInstance result, int partsAdded, int damagedParts)
    {
        int cost = input.GetItem() == result.GetItem() ? 0 : partsAdded;
        foreach (KeyValuePair<Enchantment, int> enchantment in EnchantmentHelper.GetEnchantments(input))
            cost += GetCost(enchantment.Key) * enchantment.Value + 1;
        cost += (1 + damagedParts) * EnchantmentHelper.GetEnchantments(result).Count;
        return Math.Max(cost, 1);
    }

    private static int GetCost(Enchantment enchantment) => enchantment.GetRarity().Weight switch
    {
        1 => 8,
        2 => 4,
        <= 5 => 2,
        _ => 1
    };

    private static bool IsSameKind(Item input, Item result)
    {
        foreach (Tag<Item> kind in s_toolKinds)
            if (kind.Contains(input) && kind.Contains(result))
                return true;
        return (input is BowItem && result is BowItem) || (input is CrossbowItem && result is CrossbowItem) ||
               (input is FishingRodItem && result is FishingRodItem) ||
               (input is ArmorItem worn && result is ArmorItem made && worn.Slot == made.Slot);
    }
}

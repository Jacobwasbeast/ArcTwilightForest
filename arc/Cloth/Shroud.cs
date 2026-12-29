using System.Collections.Generic;
using Arc.Api.Tags;
using ConsolesForever.Items;
using ConsolesForever.Items.Combat;
using ConsolesForever.Nbt;

namespace ArcTwilightForest.Cloth;

internal static class Shroud
{
    internal const string Description = "item.twilightforest.emperors_cloth.desc";
    private const string Key = "EmperorsCloth";

    private static readonly Tag<Item> s_wearable = TagRegistry.Item(TwilightRegistry.Id("emperors_cloth_applicable"));

    internal static bool IsOn(ItemInstance stack) => stack.Tag != null && stack.Tag.GetBoolean(Key);

    internal static bool CanCover(ItemInstance stack) =>
        !stack.IsEmpty() && IsWearable(stack.GetItem()) && !IsOn(stack);

    internal static List<Item> FindWearables()
    {
        var wearables = new List<Item>();
        foreach (Item item in Item.ItemRegistry.InverseRegistry.Keys)
            if (IsWearable(item))
                wearables.Add(item);
        return wearables;
    }

    internal static ItemInstance Cover(ItemInstance stack)
    {
        ItemInstance covered = stack.Copy();
        covered.SetCount(1);
        covered.Tag ??= new CompoundTag();
        covered.Tag.PutBoolean(Key, true);
        return covered;
    }

    internal static void Clean(ItemInstance stack)
    {
        stack.Tag.Remove(Key);
        if (stack.Tag.IsEmpty())
            stack.Tag = null;
    }

    private static bool IsWearable(Item item) => item is ArmorItem || s_wearable.Contains(item);
}

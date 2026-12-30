using System.Collections.Generic;
using ConsolesForever.Items;
using ConsolesForever.Items.Enchantments;

namespace ArcTwilightForest.Gear;

internal static class GearEnchantments
{
    private static readonly Dictionary<Item, (string Name, int Level)[]> s_built = new();

    internal static void Add(Item item, params (string Name, int Level)[] enchantments) =>
        s_built[item] = enchantments;

    internal static ItemInstance MakeStack(Item item)
    {
        var stack = new ItemInstance(item);
        if (!s_built.TryGetValue(item, out (string Name, int Level)[] enchantments))
            return stack;
        foreach ((string name, int level) in enchantments)
            stack.Enchant(ConsolesForever.Items.Enchantments.Enchantments.Get(name), level);
        return stack;
    }
}

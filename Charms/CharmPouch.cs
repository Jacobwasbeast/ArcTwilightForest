using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Util;

namespace ArcTwilightForest.Charms;

internal static class CharmPouch
{
    internal static ItemInstance Take(Player player, Item charm)
    {
        Inventory inventory = player.Inventory;
        ItemInstance found = Find(inventory.Armor, charm) ?? Find(inventory.Items, charm) ??
                             Find(inventory.Offhand, charm);
        if (found == null)
            return ItemInstance.Empty;
        ItemInstance taken = found.Copy();
        taken.SetCount(1);
        found.Shrink(1);
        return taken;
    }

    private static ItemInstance Find(NonNullList<ItemInstance> slots, Item charm)
    {
        foreach (ItemInstance stack in slots.Items)
            if (!stack.IsEmpty() && stack.GetItem() == charm)
                return stack;
        return null;
    }
}

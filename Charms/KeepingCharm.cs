using Arc.Api.Attachments;
using Arc.Api.Tags;
using Arc.Api.Util;
using ArcTwilightForest.Caskets;
using ArcTwilightForest.Sounds;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Players;
using ConsolesForever.Util;

namespace ArcTwilightForest.Charms;

internal static class KeepingCharm
{
    private const int HotbarSize = 9;

    private static readonly Tag<Item> s_alwaysKept =
        TagRegistry.Item(new Identifier(TwilightForestMod.Id, "kept_on_death"));

    internal static void Protect(ServerPlayer player)
    {
        if (player.Abilities.Instabuild)
            return;
        var kept = new Inventory(player);
        ItemInstance charm = UseCharm(player, kept);
        KeepTagged(player.Inventory.Items, kept.Items);
        KeepTagged(player.Inventory.Armor, kept.Armor);
        KeepTagged(player.Inventory.Offhand, kept.Offhand);
        if (!CasketBurial.Bury(player))
            CasketBurial.KeepLoneCasket(player, kept);
        if (!kept.IsEmpty() || !charm.IsEmpty())
            player.Attachments().Set(TwilightCharms.Kept, new KeptItems(kept.Save(new ListTag()), charm));
    }

    internal static void Return(ServerPlayer oldPlayer, ServerPlayer newPlayer, bool alive)
    {
        if (alive || !newPlayer.Attachments().Has(TwilightCharms.Kept))
            return;
        KeptItems stored = newPlayer.Attachments().Get(TwilightCharms.Kept);
        newPlayer.Attachments().Remove(TwilightCharms.Kept);
        var kept = new Inventory(newPlayer);
        kept.Load(stored.Slots);
        for (uint slot = 0; slot < kept.GetContainerSize(); ++slot)
        {
            ItemInstance stack = kept.GetItem(slot);
            if (stack.IsEmpty())
                continue;
            if (newPlayer.Inventory.GetItem(slot).IsEmpty())
                newPlayer.Inventory.SetItem(slot, stack);
            else
                newPlayer.Inventory.PlaceItemBackInInventory(newPlayer.Level, stack);
        }

        if (!stored.Charm.IsEmpty())
            CharmNotice.Send(newPlayer, stored.Charm, TwilightSounds.CharmKeep);
    }

    private static ItemInstance UseCharm(Player player, Inventory kept)
    {
        ItemInstance charm = Apply(player, kept, TwilightCharms.KeepAll, 0, Inventory.InventorySize);
        if (charm.IsEmpty())
            charm = Apply(player, kept, TwilightCharms.KeepHotbar, 0, HotbarSize);
        int selected = player.Inventory.Selected;
        if (charm.IsEmpty() && Inventory.IsHotbarSlot(selected))
            charm = Apply(player, kept, TwilightCharms.KeepHeld, selected, selected + 1);
        return charm;
    }

    private static ItemInstance Apply(Player player, Inventory kept, Item charm, int start, int end)
    {
        Inventory carried = player.Inventory;
        if (!HasOther(carried.Items, charm, start, end) &&
            !HasOther(carried.Armor, charm, 0, carried.Armor.Items.Length) &&
            !HasOther(carried.Offhand, charm, 0, carried.Offhand.Items.Length))
            return ItemInstance.Empty;
        ItemInstance used = CharmPouch.Take(player, charm);
        if (used.IsEmpty())
            return used;
        bool isCasketLeft = charm == TwilightCharms.KeepAll;
        isCasketLeft = Move(carried.Items, kept.Items, start, end, isCasketLeft);
        isCasketLeft = Move(carried.Armor, kept.Armor, 0, carried.Armor.Items.Length, isCasketLeft);
        Move(carried.Offhand, kept.Offhand, 0, carried.Offhand.Items.Length, isCasketLeft);
        return used;
    }

    private static bool HasOther(NonNullList<ItemInstance> slots, Item charm, int start, int end)
    {
        for (int i = start; i < end; ++i)
            if (!slots.Items[i].IsEmpty() && slots.Items[i].GetItem() != charm)
                return true;
        return false;
    }

    private static bool Move(NonNullList<ItemInstance> from, NonNullList<ItemInstance> to, int start, int end,
        bool isCasketLeft)
    {
        for (int i = start; i < end; ++i)
        {
            ItemInstance stack = from.Items[i];
            if (stack.IsEmpty())
                continue;
            ItemInstance left = ItemInstance.Empty;
            if (!isCasketLeft && CasketBurial.IsCasket(stack))
            {
                left = stack.Split(1);
                isCasketLeft = true;
            }

            if (!stack.IsEmpty())
                to.Items[i] = stack;
            from.Items[i] = left;
        }

        return isCasketLeft;
    }

    private static void KeepTagged(NonNullList<ItemInstance> from, NonNullList<ItemInstance> to)
    {
        for (int i = 0; i < from.Items.Length; ++i)
        {
            if (from.Items[i].IsEmpty() || !s_alwaysKept.Contains(from.Items[i].GetItem()))
                continue;
            to.Items[i] = from.Items[i];
            from.Items[i] = ItemInstance.Empty;
        }
    }
}

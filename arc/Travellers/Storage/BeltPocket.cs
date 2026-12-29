using Arc.Api.Tags;
using ArcTwilightForest.Sounds;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Players;
using ConsolesForever.Sounds;
using ConsolesForever.Util;

namespace ArcTwilightForest.Travellers.Storage;

internal static class BeltPocket
{
    internal const int Slots = 9;

    private const string StoreTag = "Belt";

    private static readonly Tag<Item> s_banned = TagRegistry.Item(TwilightRegistry.Id("travellers_belt_blacklisted"));

    internal static bool IsOn(ItemInstance gear) =>
        gear.GetItem() == TravellersGear.Belt || Upgrades.SwapHotbar.IsOn(gear);

    internal static bool IsFilled(ItemInstance gear) => gear.HasTag() && gear.Tag.Contains(StoreTag, Tag.TagCompound);

    internal static NonNullList<ItemInstance> Read(ItemInstance gear)
    {
        NonNullList<ItemInstance> items = NonNullList<ItemInstance>.WithSize(Slots, ItemInstance.Empty);
        if (IsFilled(gear))
            ContainerHelper.LoadAllItems(gear.Tag.GetCompound(StoreTag), items);
        return items;
    }

    internal static void Move(ItemInstance from, ItemInstance to)
    {
        if (!IsFilled(from))
            return;
        to.Tag ??= new CompoundTag();
        to.Tag.Put(StoreTag, from.Tag.GetCompound(StoreTag).Copy());
    }

    internal static void Empty(ItemInstance gear)
    {
        if (gear.HasTag())
            gear.Tag.Remove(StoreTag);
    }

    internal static void Swap(ServerPlayer player)
    {
        ItemInstance gear = player.GetItemSlot(EquipmentSlot.Legs);
        if (!IsOn(gear) || Spectators.Has(player))
            return;
        bool isBroken = TravellersItem.IsBroken(gear);
        NonNullList<ItemInstance> stored = Read(gear);
        bool hasChanged = false;
        for (uint i = 0; i < Slots; ++i)
        {
            ItemInstance held = player.Inventory.GetItem(i);
            ItemInstance kept = stored.OpIndex(i);
            if ((held.IsEmpty() && kept.IsEmpty()) || !CanHold(held) || (isBroken && !held.IsEmpty()))
                continue;
            stored.Set(i, held);
            player.Inventory.SetItem(i, kept);
            hasChanged = true;
        }

        if (!hasChanged)
            return;
        Write(gear, stored);
        player.InventoryMenu.BroadcastChanges();
        player.Level.PlaySound(null, player.X, player.Y, player.Z, TwilightSounds.SwapHotbar, SoundSource.Players, 1.0f,
            1.0f, TwilightSounds.Range);
    }

    private static void Write(ItemInstance gear, NonNullList<ItemInstance> items)
    {
        CompoundTag saved = ContainerHelper.SaveAllItems(new CompoundTag(), items, false);
        if (saved.IsEmpty())
        {
            Empty(gear);
            return;
        }

        gear.Tag ??= new CompoundTag();
        gear.Tag.Put(StoreTag, saved);
    }

    private static bool CanHold(ItemInstance stack) =>
        stack.IsEmpty() || (stack.GetItem().CanFitInsideContainerItems() && !IsOn(stack) &&
            !s_banned.Contains(stack.GetItem()));
}

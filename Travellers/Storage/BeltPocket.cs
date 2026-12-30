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


    private static readonly Tag<Item> s_banned = TagRegistry.Item(TwilightRegistry.Id("travellers_belt_blacklisted"));

    internal static bool IsOn(ItemInstance gear) =>
        gear.GetItem() == TravellersGear.Belt || Upgrades.SwapHotbar.IsOn(gear);

    internal static void Swap(ServerPlayer player)
    {
        ItemInstance gear = player.GetItemSlot(EquipmentSlot.Legs);
        if (!IsOn(gear) || Spectators.Has(player))
            return;
        bool isBroken = TravellersItem.IsBroken(gear);
        NonNullList<ItemInstance> stored = GearStore.Belt.Read(gear);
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
        GearStore.Belt.Write(gear, stored);
        player.InventoryMenu.BroadcastChanges();
        player.Level.PlaySound(null, player.X, player.Y, player.Z, TwilightSounds.SwapHotbar, SoundSource.Players, 1.0f,
            1.0f, TwilightSounds.Range);
    }

    private static bool CanHold(ItemInstance stack) =>
        stack.IsEmpty() || (stack.GetItem().CanFitInsideContainerItems() && !IsOn(stack) &&
            !s_banned.Contains(stack.GetItem()));
}

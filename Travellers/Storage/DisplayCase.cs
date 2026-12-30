using ArcTwilightForest.Flasks;
using ArcTwilightForest.Sounds;
using ArcTwilightForest.Trinkets;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Tools;
using ConsolesForever.Menus.Slots;
using ConsolesForever.Server.Players;
using ConsolesForever.Sounds;
using ConsolesForever.Util;

namespace ArcTwilightForest.Travellers.Storage;

internal static class DisplayCase
{
    internal const int Maps = 3;
    internal const int Compass = 3;
    internal const int Clock = 4;
    internal const int MoonDial = 5;
    internal const int Slots = 6;
    internal const int NoMap = -1;
    private const string ActiveMapTag = "ActiveMap";
    private const float Volume = 0.8f;
    private const float PitchRange = 0.4f;

    internal static int GetActiveMap(ItemInstance gear) =>
        GearStore.Display.Find(gear) is { } stored ? stored.GetInt(ActiveMapTag) : NoMap;

    internal static void CycleMap(ServerPlayer player)
    {
        ItemInstance gear = player.GetItemSlot(EquipmentSlot.Head);
        if (!Upgrades.ItemDisplay.IsWorking(player, gear) || GearStore.Display.Find(gear) == null)
            return;
        int current = GetActiveMap(gear);
        int next = FindNextMap(GearStore.Display.Read(gear), current);
        if (next == current)
            return;
        SetActiveMap(gear, next);
        player.InventoryMenu.BroadcastChanges();
        player.Level.PlaySound(null, player.X, player.Y, player.Z,
            next == NoMap ? TwilightSounds.CycleMapsEmpty : TwilightSounds.CycleMaps, SoundSource.Players, 1.0f, 1.0f,
            TwilightSounds.Range);
    }

    internal static bool TryClick(Slot slot, Player player)
    {
        ItemInstance carried = player.Inventory.Carried;
        ItemInstance resting = slot.GetItem();
        if (CanOpen(carried))
        {
            if (resting.IsEmpty())
                PlaceFirst(carried, slot, player);
            else if (slot.MayPickup(player) && TrySwap(carried, resting, player, out ItemInstance left))
                slot.Set(left);
        }
        else if (CanOpen(resting) && slot.MayPickup(player))
        {
            if (carried.IsEmpty())
                player.Inventory.SetCarried(TakeFirst(resting, null, player));
            else if (TrySwap(resting, carried, player, out ItemInstance left))
                player.Inventory.SetCarried(left);
        }
        else
            return false;

        slot.SetChanged();
        return true;
    }

    private static bool CanOpen(ItemInstance gear) => gear.GetCount() == 1 && Upgrades.ItemDisplay.IsOn(gear);

    private static bool Accepts(int place, ItemInstance stack) => place switch
    {
        Compass => stack.GetItem() == Items.Compass,
        Clock => stack.GetItem() == Items.Clock,
        MoonDial => stack.GetItem() is MoonDialItem,
        _ => stack.GetItem() is MapItem
    };

    private static void PlaceFirst(ItemInstance gear, Slot slot, Player player)
    {
        ItemInstance taken = TakeFirst(gear, slot, player);
        if (!taken.IsEmpty())
            slot.Set(taken);
    }

    private static ItemInstance TakeFirst(ItemInstance gear, Slot target, Player player)
    {
        NonNullList<ItemInstance> items = GearStore.Display.Read(gear);
        for (uint i = 0; i < Slots; ++i)
        {
            ItemInstance stored = items.OpIndex(i);
            if (stored.IsEmpty() || (target != null && !target.MayPlace(stored)))
                continue;
            int active = GetActiveMap(gear);
            if (active == i)
                active = FindNextMap(items, active);
            items.Set(i, ItemInstance.Empty);
            GearStore.Display.Write(gear, items);
            SetActiveMap(gear, active);
            Play(player);
            return stored;
        }

        return ItemInstance.Empty;
    }

    private static bool TrySwap(ItemInstance gear, ItemInstance offered, Player player, out ItemInstance left)
    {
        left = offered;
        NonNullList<ItemInstance> items = GearStore.Display.Read(gear);
        int place = FindPlace(items, offered);
        if (place == NoMap)
            return false;
        ItemInstance replaced = items.OpIndex((uint)place);
        if (!replaced.IsEmpty() && ItemInstance.IsSame(replaced, offered) && ItemInstance.TagMatches(replaced, offered))
            return false;
        bool isFirstMap = place < Maps && FindNextMap(items, NoMap) is NoMap;
        items.Set((uint)place, offered.Split(1));
        GearStore.Display.Write(gear, items);
        if (isFirstMap)
            SetActiveMap(gear, place);
        Play(player);
        if (replaced.IsEmpty())
        {
            if (offered.IsEmpty())
                left = ItemInstance.Empty;
            return true;
        }

        left = replaced;
        if (!offered.IsEmpty())
            FlaskItem.Give(player, offered);
        return true;
    }

    private static int FindPlace(NonNullList<ItemInstance> items, ItemInstance offered)
    {
        int first = NoMap;
        for (int i = 0; i < Slots; ++i)
        {
            if (!Accepts(i, offered))
                continue;
            if (items.OpIndex((uint)i).IsEmpty())
                return i;
            if (first == NoMap)
                first = i;
        }

        return first;
    }

    private static int FindNextMap(NonNullList<ItemInstance> items, int current)
    {
        for (int i = current + 1; i < Maps; ++i)
            if (!items.OpIndex((uint)i).IsEmpty())
                return i;
        return NoMap;
    }

    private static void SetActiveMap(ItemInstance gear, int place) =>
        GearStore.Display.Find(gear)?.PutInt(ActiveMapTag, place);

    private static void Play(Player player)
    {
        if (!player.Level.IsClientSide)
            player.Level.PlaySound(null, player.X, player.Y, player.Z, SoundEvents.ArmorEquipGeneric,
                SoundSource.Players, Volume, Volume + player.Level.Random.NextFloat() * PitchRange,
                TwilightSounds.Range);
    }
}

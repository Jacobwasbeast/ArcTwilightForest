using Arc.Api.Attachments;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Tools;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Players;
using ConsolesForever.Util;

namespace ArcTwilightForest.Travellers.Storage;

internal sealed class DisplayContents
{
    private const int HeadSlot = 39;

    private static AttachmentType<DisplayContents> s_type;

    private CompoundTag _source;
    private int _activeMap = DisplayCase.NoMap;
    private NonNullList<ItemInstance> _items;

    internal static void Register() => s_type = AttachmentRegistry
        .Create<DisplayContents>(TwilightRegistry.Id("item_display")).InitialValue(() => new DisplayContents())
        .Register();

    internal static DisplayContents Find(Player player)
    {
        ItemInstance gear = player.GetItemSlot(EquipmentSlot.Head);
        if (!Upgrades.ItemDisplay.IsWorking(player, gear) || GearStore.Display.Find(gear) is not { } source)
            return null;
        DisplayContents contents = player.Attachments().GetOrCreate(s_type);
        contents.Refresh(gear, source);
        return contents;
    }

    internal static void Tick(ServerPlayer player)
    {
        if (Find(player) is not { } contents || contents.ActiveMap.GetItem() is not MapItem item)
            return;
        ItemInstance map = contents.ActiveMap;
        int id = MapItem.GetMapId(map);
        item.InventoryTick(map, player.Level, player, HeadSlot, true);
        if (MapItem.GetMapId(map) != id)
            GearStore.Display.Write(player.GetItemSlot(EquipmentSlot.Head), contents._items);
        if (item.GetUpdatePacket(map, player.Level, player) is { } packet)
            player.Connection.Send(packet);
    }

    internal ItemInstance ActiveMap =>
        _activeMap == DisplayCase.NoMap ? ItemInstance.Empty : _items.OpIndex((uint)_activeMap);

    internal bool HasMaps
    {
        get
        {
            for (int i = 0; i < DisplayCase.Maps; ++i)
                if (Has(i))
                    return true;
            return false;
        }
    }

    internal bool Has(int place) => !_items.OpIndex((uint)place).IsEmpty();

    private void Refresh(ItemInstance gear, CompoundTag source)
    {
        _activeMap = DisplayCase.GetActiveMap(gear);
        if (_source == source)
            return;
        _source = source;
        _items = GearStore.Display.Read(gear);
    }
}

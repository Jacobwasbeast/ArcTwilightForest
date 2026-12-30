using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;
using ConsolesForever.Util;

namespace ArcTwilightForest.Travellers.Storage;

internal sealed class GearStore
{
    private const string ItemsTag = "Items";

    private readonly string _name;
    private readonly uint _slots;

    private GearStore(string name, uint slots)
    {
        _name = name;
        _slots = slots;
    }

    internal static GearStore Belt { get; } = new("Belt", BeltPocket.Slots);
    internal static GearStore Display { get; } = new("Display", DisplayCase.Slots);
    internal static GearStore[] All { get; } = { Belt, Display };

    internal CompoundTag Find(ItemInstance gear) =>
        gear.HasTag() && gear.Tag.Contains(_name, Tag.TagCompound) ? gear.Tag.GetCompound(_name) : null;

    internal NonNullList<ItemInstance> Read(ItemInstance gear)
    {
        NonNullList<ItemInstance> items = NonNullList<ItemInstance>.WithSize(_slots, ItemInstance.Empty);
        if (Find(gear) is { } stored)
            ContainerHelper.LoadAllItems(stored, items);
        return items;
    }

    internal void Write(ItemInstance gear, NonNullList<ItemInstance> items)
    {
        CompoundTag saved = Find(gear) is { } stored ? (CompoundTag)stored.Copy() : new CompoundTag();
        saved.Remove(ItemsTag);
        ContainerHelper.SaveAllItems(saved, items, false);
        if (!saved.Contains(ItemsTag))
        {
            Empty(gear);
            return;
        }

        gear.Tag ??= new CompoundTag();
        gear.Tag.Put(_name, saved);
    }

    internal void Move(ItemInstance from, ItemInstance to)
    {
        if (Find(from) is not { } stored)
            return;
        to.Tag ??= new CompoundTag();
        to.Tag.Put(_name, stored.Copy());
    }

    internal void Empty(ItemInstance gear)
    {
        if (gear.HasTag())
            gear.Tag.Remove(_name);
    }
}

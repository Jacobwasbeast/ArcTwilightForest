using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;

namespace ArcTwilightForest.MagicWood;

internal sealed class Storage
{
    private const int NoSlot = -1;

    private readonly IContainer _container;
    private readonly IWorldlyContainer _sided;

    internal Storage(IContainer container, double x, double y, double z)
    {
        _container = container;
        _sided = container as IWorldlyContainer;
        X = x;
        Y = y;
        Z = z;
    }

    internal double X { get; }
    internal double Y { get; }
    internal double Z { get; }
    internal int Slots => (int)_container.GetContainerSize();

    internal ItemInstance Look(int slot) => _container.GetItem((uint)slot);

    internal int Count(Item item)
    {
        int count = 0;
        for (int slot = 0; slot < Slots; ++slot)
        {
            ItemInstance stack = Look(slot);
            if (stack.GetItem() == item)
                count += stack.GetCount();
        }

        return count;
    }

    internal bool CanTake(int slot)
    {
        ItemInstance stack = Look(slot);
        if (stack.IsEmpty() || _sided == null)
            return !stack.IsEmpty();
        foreach (Direction side in Direction.Values)
        {
            if (Reaches(slot, side) && _sided.CanTakeItemThroughFace(slot, stack, side))
                return true;
        }

        return false;
    }

    internal void TakeOne(int slot)
    {
        _container.RemoveItem((uint)slot, 1);
        _container.SetChanged();
    }

    internal bool Add(ItemInstance one)
    {
        int slot = FindSlot(one);
        if (slot == NoSlot)
            return false;
        ItemInstance held = Look(slot);
        if (held.IsEmpty())
            _container.SetItem((uint)slot, one);
        else
            held.Grow(1);
        _container.SetChanged();
        return true;
    }

    private int FindSlot(ItemInstance one)
    {
        int empty = NoSlot;
        for (int slot = 0; slot < Slots; ++slot)
        {
            ItemInstance held = Look(slot);
            if (!held.IsEmpty() && !HasRoom(held, one) || !CanPut(slot, one))
                continue;
            if (!held.IsEmpty())
                return slot;
            if (empty == NoSlot)
                empty = slot;
        }

        return empty;
    }

    private bool HasRoom(ItemInstance held, ItemInstance one)
    {
        return HopperBlockEntity.CanMergeItems(held, one) && held.GetCount() < held.GetMaxStackSize() &&
               held.GetCount() < _container.GetMaxStackSize();
    }

    private bool CanPut(int slot, ItemInstance one)
    {
        if (!_container.CanPlaceItem(slot, one))
            return false;
        if (_sided == null)
            return true;
        foreach (Direction side in Direction.Values)
        {
            if (Reaches(slot, side) && _sided.CanPlaceItemThroughFace(slot, one, side))
                return true;
        }

        return false;
    }

    private bool Reaches(int slot, Direction side)
    {
        foreach (int reached in _sided.GetSlotsForFace(side))
        {
            if (reached == slot)
                return true;
        }

        return false;
    }
}

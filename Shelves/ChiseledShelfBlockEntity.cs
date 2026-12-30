using Arc.Api.Util;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;
using ConsolesForever.Util;

namespace ArcTwilightForest.Shelves;

public sealed class ChiseledShelfBlockEntity : BlockEntity, IContainer, ITickable
{
    private const string LastSlotTag = "last_interacted_slot";
    private const string NameKey = "block.twilightforest.chiseled_canopy_bookshelf";
    private const double Reach = 8.0;
    private const int Untouched = -1;

    private readonly NonNullList<ItemInstance> _books =
        NonNullList<ItemInstance>.WithSize(ChiseledShelfBlock.SlotCount, ItemInstance.Empty);

    internal int LastSlot { get; private set; } = Untouched;
    internal ShelfSpawner Spawner { get; } = new();

    private bool IsHaunted => ChiseledShelfBlock.IsHaunted(Level, Pos);

    public override void Tick()
    {
        if (!Level.IsClientSide && IsHaunted)
            Spawner.Tick(this);
    }

    public override ulong GetType() => TwilightShelving.Type.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new ChiseledShelfBlockEntity { LastSlot = LastSlot };
        for (uint i = 0; i < ChiseledShelfBlock.SlotCount; ++i)
            copy._books.Set(i, _books.OpIndex(i).Copy());
        Clone(copy);
        return copy;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        ClearContent();
        ContainerHelper.LoadAllItems(tag, _books);
        Spawner.Load(tag);
        LastSlot = tag.Contains(LastSlotTag) ? tag.GetInt(LastSlotTag) : Untouched;
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        ContainerHelper.SaveAllItems(tag, _books);
        Spawner.Save(tag);
        tag.PutInt(LastSlotTag, LastSlot);
        return base.Save(tag);
    }

    public uint GetContainerSize() => ChiseledShelfBlock.SlotCount;

    public bool IsEmpty()
    {
        for (uint i = 0; i < ChiseledShelfBlock.SlotCount; ++i)
        {
            if (!_books.OpIndex(i).IsEmpty())
                return false;
        }

        return true;
    }

    public bool IsFull()
    {
        for (uint i = 0; i < ChiseledShelfBlock.SlotCount; ++i)
        {
            if (_books.OpIndex(i).IsEmpty())
                return false;
        }

        return true;
    }

    public ItemInstance GetItem(uint slot) => _books.OpIndex(slot);

    public ItemInstance RemoveItem(uint slot, int count)
    {
        ItemInstance taken = _books.OpIndex(slot);
        if (taken.IsEmpty() || count <= 0 || IsHaunted)
            return ItemInstance.Empty;
        Empty((int)slot);
        return taken;
    }

    public ItemInstance RemoveItemNoUpdate(int slot)
    {
        ItemInstance taken = _books.OpIndex((uint)slot);
        _books.Set((uint)slot, ItemInstance.Empty);
        return taken;
    }

    public void SetItem(uint slot, ItemInstance itemInstance)
    {
        if (itemInstance.IsEmpty())
        {
            RemoveItem(slot, 1);
            return;
        }

        if (!ChiseledShelfBlock.IsBook(itemInstance))
            return;
        _books.Set(slot, itemInstance);
        ShowSlot((int)slot, true);
    }

    public int GetMaxStackSize() => 1;

    public bool StillValid(Player player) => Level.GetBlockEntity(Pos) == this &&
                                             player.DistanceToSqr(Pos.X + 0.5, Pos.Y + 0.5, Pos.Z + 0.5) <=
                                             Reach * Reach;

    public void StartOpen(Player player)
    {
    }

    public void StopOpen(Player player)
    {
    }

    public bool CanPlaceItem(int slot, ItemInstance itemInstance) =>
        !IsHaunted && _books.OpIndex((uint)slot).IsEmpty() && ChiseledShelfBlock.IsBook(itemInstance);

    public int GetContainerData(int id) => 0;

    public void SetContainerData(int id, int value)
    {
    }

    public int GetContainerDataCount() => 0;

    public void ClearContent()
    {
        for (uint i = 0; i < ChiseledShelfBlock.SlotCount; ++i)
            _books.Set(i, ItemInstance.Empty);
    }

    public string GetName() => NameKey;

    public string GetCustomName() => string.Empty;

    public bool HasCustomName() => false;

    public override string GetDisplayName() => NameKey;

    internal void Empty(int slot)
    {
        _books.Set((uint)slot, ItemInstance.Empty);
        ShowSlot(slot, false);
    }

    private void ShowSlot(int slot, bool isFilled)
    {
        LastSlot = slot;
        BlockState state = Level.GetBlockState(Pos);
        if (state.GetBlock() is ChiseledShelfBlock)
            Level.SetBlock(Pos, ChiseledShelfBlock.Fill(state, slot, isFilled), Block.UpdateAll, false);
        SetChanged();
    }
}

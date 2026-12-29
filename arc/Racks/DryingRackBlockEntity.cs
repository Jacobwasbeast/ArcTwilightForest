using System;
using Arc.Api.BlockEntities;
using Arc.Api.Util;
using ArcTwilightForest.Jars;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;

namespace ArcTwilightForest.Racks;

public sealed class DryingRackBlockEntity : BlockEntity, IWorldlyContainer, IBlockEntityClientSerializable, ITickable
{
    private const string ProgressTag = "dry_time";
    private const string DryingTag = "drying";
    private const string NameKey = "gui.twilightforest.drying_jei";
    private const double Reach = 8.0;

    private static readonly int[] s_slots = { 0 };

    private ItemInstance _hung = ItemInstance.Empty;
    private DryingRecipe _recipe;
    private int _progress;

    internal bool IsDrying { get; private set; }

    public override ulong GetType() => TwilightRacks.Type.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new DryingRackBlockEntity { _hung = _hung.Copy(), _progress = _progress };
        Clone(copy);
        return copy;
    }

    public override void Tick()
    {
        if (Level.IsClientSide || _hung.IsEmpty())
            return;
        if (_recipe == null || !_recipe.Matches(_hung))
            _recipe = DryingRecipes.Find(_hung);
        bool isDrying = _recipe != null && !IsSoaked();
        if (isDrying != IsDrying)
        {
            IsDrying = isDrying;
            SetChanged();
        }

        if (!isDrying || ++_progress < _recipe.Ticks)
            return;
        Hang(_recipe.MakeResult());
    }

    public override void SetChanged()
    {
        base.SetChanged();
        if (Level is { IsClientSide: false })
            this.Sync();
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        _hung = JarContents.ReadStored(tag);
        _progress = tag.GetInt(ProgressTag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        WriteItem(tag);
        tag.PutInt(ProgressTag, _progress);
        return base.Save(tag);
    }

    public void FromClientTag(CompoundTag tag)
    {
        _hung = JarContents.ReadStored(tag);
        IsDrying = tag.GetBoolean(DryingTag);
    }

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        WriteItem(tag);
        tag.PutBoolean(DryingTag, IsDrying);
        return tag;
    }

    public uint GetContainerSize() => 1;

    public bool IsEmpty() => _hung.IsEmpty();

    public ItemInstance GetItem(uint slot) => _hung;

    public ItemInstance RemoveItem(uint slot, int count)
    {
        ItemInstance taken = _hung.Split(Math.Min(count, _hung.GetCount()));
        Hang(_hung.IsEmpty() ? ItemInstance.Empty : _hung);
        return taken;
    }

    public ItemInstance RemoveItemNoUpdate(int slot)
    {
        ItemInstance taken = _hung;
        _hung = ItemInstance.Empty;
        return taken;
    }

    public void SetItem(uint slot, ItemInstance itemInstance) => Hang(itemInstance);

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

    public bool CanPlaceItem(int slot, ItemInstance itemInstance) => _hung.IsEmpty();

    public int[] GetSlotsForFace(Direction face) => s_slots;

    public bool CanPlaceItemThroughFace(int slot, ItemInstance itemInstance, Direction face) => _hung.IsEmpty();

    public bool CanTakeItemThroughFace(int slot, ItemInstance itemInstance, Direction face) => !IsDrying;

    public int GetContainerData(int id) => 0;

    public void SetContainerData(int id, int value)
    {
    }

    public int GetContainerDataCount() => 0;

    public void ClearContent() => Hang(ItemInstance.Empty);

    public bool IsFull() => !_hung.IsEmpty();

    public string GetName() => NameKey;

    public string GetCustomName() => string.Empty;

    public bool HasCustomName() => false;

    public override string GetDisplayName() => NameKey;

    private void Hang(ItemInstance stack)
    {
        _hung = stack;
        _progress = 0;
        IsDrying = DryingRecipes.Find(stack) != null && !IsSoaked();
        SetChanged();
    }

    private bool IsSoaked() =>
        Level != null && Level.GetLiquidBlockState(Pos).GetMaterial() == Material.Water;

    private void WriteItem(CompoundTag tag)
    {
        if (!_hung.IsEmpty())
            JarContents.WriteStored(tag, _hung);
    }
}

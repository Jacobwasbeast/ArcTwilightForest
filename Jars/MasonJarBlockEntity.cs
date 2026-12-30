using System;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;

namespace ArcTwilightForest.Jars;

public sealed class MasonJarBlockEntity : JarBlockEntity, IContainer
{
    private const string TurnTag = "rotation";
    private const string NameKey = "block.twilightforest.mason_jar";
    private const float TurnStep = 22.5f;
    private const int Turns = 16;
    private const int LargestStack = 64;
    private const double Reach = 8.0;

    private ItemInstance _stored = ItemInstance.Empty;
    private int _turn;

    internal float Degrees => _turn * TurnStep;

    public override ulong GetType() => TwilightJars.MasonJarType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new MasonJarBlockEntity { Lid = Lid, _stored = _stored.Copy(), _turn = _turn };
        Clone(copy);
        return copy;
    }

    public override void SetChanged()
    {
        if (Level is { IsClientSide: false })
            MasonJarBlock.Shine(Level, Pos, _stored);
        base.SetChanged();
    }

    public uint GetContainerSize() => 1;

    public bool IsEmpty() => _stored.IsEmpty();

    public ItemInstance GetItem(uint slot) => _stored;

    public ItemInstance RemoveItem(uint slot, int count)
    {
        ItemInstance taken = _stored.Split(Math.Min(count, _stored.GetCount()));
        if (_stored.IsEmpty())
            _stored = ItemInstance.Empty;
        SetChanged();
        return taken;
    }

    public ItemInstance RemoveItemNoUpdate(int slot)
    {
        ItemInstance taken = _stored;
        _stored = ItemInstance.Empty;
        return taken;
    }

    public void SetItem(uint slot, ItemInstance itemInstance)
    {
        _stored = itemInstance;
        SetChanged();
    }

    public int GetMaxStackSize() => LargestStack;

    public bool StillValid(Player player)
    {
        return Level.GetBlockEntity(Pos) == this &&
               player.DistanceToSqr(Pos.X + 0.5, Pos.Y + 0.5, Pos.Z + 0.5) <= Reach * Reach;
    }

    public void StartOpen(Player player)
    {
    }

    public void StopOpen(Player player)
    {
    }

    public bool CanPlaceItem(int slot, ItemInstance itemInstance)
    {
        return itemInstance.GetItem().CanFitInsideContainerItems();
    }

    public int GetContainerData(int id) => 0;

    public void SetContainerData(int id, int value)
    {
    }

    public int GetContainerDataCount() => 0;

    public void ClearContent()
    {
        _stored = ItemInstance.Empty;
        SetChanged();
    }

    public bool IsFull() => !_stored.IsEmpty();

    public string GetName() => NameKey;

    public string GetCustomName() => string.Empty;

    public bool HasCustomName() => false;

    public override string GetDisplayName() => NameKey;

    internal void Face(LivingEntity viewer)
    {
        _turn = (int)MathF.Round((viewer.YRot + 180.0f) / TurnStep, MidpointRounding.AwayFromZero) & (Turns - 1);
    }

    internal void Fill(ItemInstance stack, int turn)
    {
        _stored = stack;
        _turn = turn & Turns - 1;
        SetChanged();
    }

    internal int GetRoomFor(ItemInstance stack)
    {
        if (!CanPlaceItem(0, stack))
            return 0;
        if (_stored.IsEmpty())
            return stack.GetMaxStackSize();
        return ItemInstance.IsSame(_stored, stack) && ItemInstance.TagMatches(_stored, stack)
            ? _stored.GetMaxStackSize() - _stored.GetCount()
            : 0;
    }

    internal void Add(ItemInstance stack, int count)
    {
        if (_stored.IsEmpty())
        {
            _stored = stack.Copy();
            _stored.SetCount(count);
        }
        else
        {
            _stored.Grow(count);
        }

        SetChanged();
    }

    internal override ItemInstance MakeItem() => JarContents.MakeJar(TwilightJars.MasonJar, Lid, _stored);

    protected override void Read(CompoundTag tag)
    {
        base.Read(tag);
        _stored = JarContents.ReadStored(tag);
        _turn = tag.GetInt(TurnTag);
    }

    protected override void Write(CompoundTag tag)
    {
        base.Write(tag);
        if (!_stored.IsEmpty())
            JarContents.WriteStored(tag, _stored);
        tag.PutInt(TurnTag, _turn);
    }
}

using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;
using ConsolesForever.Network.Packets.Clientbound.Containers;
using ConsolesForever.Core;
using ConsolesForever.Sounds;
using ConsolesForever.Util;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Caskets;

public sealed class CasketBlockEntity : RandomizableLockableContainerBlockEntity
{
    internal const int Size = 45;
    private const int StackLimit = 64;
    private const int LidEvent = 1;
    private const int RecheckTicks = 5;
    private const double Reach = 5.0;
    private const float Volume = 0.5f;

    private readonly CasketLid _lid = new();
    private NonNullList<ItemInstance> _items = NonNullList<ItemInstance>.WithSize(Size, ItemInstance.Empty);
    private int _viewers;

    public override ulong GetType() => TwilightCaskets.Type.GetGameType();

    public override NonNullList<ItemInstance> GetItems() => _items;

    public override void SetItems(NonNullList<ItemInstance> items) => _items = items;

    public override uint GetContainerSize() => Size;

    public override int GetMaxStackSize() => StackLimit;

    public override bool IsEmpty()
    {
        foreach (ItemInstance stack in _items.Items)
            if (!stack.IsEmpty())
                return false;
        return true;
    }

    public override void SetChanged() => BlockEntitySetChanged();

    public override string GetName() =>
        HasCustomName() ? CustomName.Get() : L10N.GetString(GetBlock().GetDescriptionId(0));

    public override string GetCustomName() => HasCustomName() ? CustomName.Get() : "";

    public override NameData GetNetworkNameData() =>
        HasCustomName() ? base.GetNetworkNameData() : new NameData(GetName(), "", true, false);

    public override AbstractContainerMenu CreateMenu(Inventory inventory, Player player)
    {
        UnpackLootTable(player);
        return new ChestMenu(inventory, this, player);
    }

    public override int GetTypeId(bool large) => ClientboundContainerOpenPacket.Container;

    public override void StartOpen(Player player)
    {
        if (player.IsSpectator())
            return;
        if (_viewers++ == 0)
            Play(((CasketBlock)GetBlock()).Sounds.Open);
        Level.BlockEvent(Pos, GetBlock(), LidEvent, _viewers);
        Level.AddToTickNextTick(Pos, GetBlock(), RecheckTicks);
    }

    public override void StopOpen(Player player)
    {
        if (!player.IsSpectator())
            RecheckOpen();
    }

    public override bool TriggerEvent(int id, int param)
    {
        if (id != LidEvent)
            return base.TriggerEvent(id, param);
        _lid.Move(param > 0, Level.GetGameTime());
        return true;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        CustomName.LoadFromTag(tag);
        _items = NonNullList<ItemInstance>.WithSize(Size, ItemInstance.Empty);
        if (!TryLoadLootTable(tag))
            ContainerHelper.LoadAllItems(tag, _items);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        CustomName.SaveToTag(tag);
        if (!TrySaveLootTable(tag))
            ContainerHelper.SaveAllItems(tag, _items);
        return tag;
    }

    public override BlockEntity Clone()
    {
        var copy = new CasketBlockEntity();
        Clone(copy);
        for (int i = 0; i < Size; ++i)
            copy._items.Items[i] = _items.Items[i].Copy();
        copy.CustomName.Set(CustomName.Raw(), CustomName.Uuid, CustomName.ChatCensored, CustomName.UuidLocal);
        return copy;
    }

    internal float GetOpenness(float partialTicks) => _lid.GetOpenness(Level.GetGameTime() + partialTicks);

    internal void RecheckOpen()
    {
        int viewers = CountViewers();
        if (_viewers > 0 && viewers == 0)
            Play(((CasketBlock)GetBlock()).Sounds.Close);
        if (viewers != _viewers)
            Level.BlockEvent(Pos, GetBlock(), LidEvent, viewers);
        _viewers = viewers;
        if (viewers > 0)
            Level.AddToTickNextTick(Pos, GetBlock(), RecheckTicks);
    }

    private int CountViewers()
    {
        AABB range = AABB.NewTemp(Pos.X - Reach, Pos.Y - Reach, Pos.Z - Reach, Pos.X + 1 + Reach,
            Pos.Y + 1 + Reach, Pos.Z + 1 + Reach);
        int count = 0;
        foreach (Entity entity in Level.GetEntitiesOfClass(typeof(Player), range))
            if (((Player)entity).ContainerMenu is ChestMenu menu && menu.GetContainer() == this)
                ++count;
        return count;
    }

    private void Play(SoundEvent sound) => Level.PlaySound(null, Pos, sound, SoundSource.Blocks, Volume,
        Level.Random.NextFloat() * 0.1f + 0.9f, TwilightSounds.Range);
}

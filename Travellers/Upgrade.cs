using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcTwilightForest.Travellers;

internal sealed class Upgrade
{
    private const string StoreTag = "Upgrades";
    private const string TextPrefix = "travellers_gear.modifier." + TwilightForestMod.Id + ".";

    internal Upgrade(string name, EquipmentSlot slot)
    {
        Name = name;
        Slot = slot;
    }

    internal string Name { get; }
    internal EquipmentSlot Slot { get; }
    internal bool WorksWhenBroken { get; init; }
    internal string TitleKey => TextPrefix + Name;
    internal string DescriptionKey => TitleKey + ".description";

    internal bool IsOn(ItemInstance stack) =>
        stack.HasTag() && stack.Tag.Contains(StoreTag, Tag.TagCompound) &&
        stack.Tag.GetCompound(StoreTag).GetBoolean(Name);

    internal bool IsWorking(LivingEntity wearer) => IsWorking(wearer, wearer.GetItemSlot(Slot));

    internal bool IsWorking(LivingEntity wearer, ItemInstance worn) =>
        !worn.IsEmpty() && IsOn(worn) && !Spectators.Has(wearer) && (WorksWhenBroken || !TravellersItem.IsBroken(worn));

    internal void Fit(ItemInstance stack)
    {
        stack.Tag ??= new CompoundTag();
        CompoundTag store = stack.Tag.GetCompound(StoreTag);
        store.PutBoolean(Name, true);
        stack.Tag.Put(StoreTag, store);
    }

    internal void Remove(ItemInstance stack)
    {
        CompoundTag store = stack.Tag.GetCompound(StoreTag);
        store.Remove(Name);
        if (store.IsEmpty())
            RemoveAll(stack);
    }

    internal static bool HasAny(ItemInstance stack) =>
        stack.HasTag() && stack.Tag.Contains(StoreTag, Tag.TagCompound);

    internal static void RemoveAll(ItemInstance stack)
    {
        if (!stack.HasTag())
            return;
        stack.Tag.Remove(StoreTag);
        if (stack.Tag.IsEmpty())
            stack.Tag = null;
    }
}

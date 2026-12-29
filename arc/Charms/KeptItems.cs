using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcTwilightForest.Charms;

internal sealed class KeptItems
{
    private const string SlotsKey = "Slots";
    private const int CompoundType = 10;
    private const string CharmKey = "Charm";

    internal KeptItems(ListTag slots, ItemInstance charm)
    {
        Slots = slots;
        Charm = charm;
    }

    internal ListTag Slots { get; }
    internal ItemInstance Charm { get; }

    internal static void Save(CompoundTag tag, KeptItems kept)
    {
        tag.Put(SlotsKey, kept.Slots);
        if (!kept.Charm.IsEmpty())
            tag.Put(CharmKey, kept.Charm.Save(new CompoundTag()));
    }

    internal static KeptItems Load(CompoundTag tag)
    {
        return new KeptItems(tag.GetList(SlotsKey, CompoundType),
            tag.Contains(CharmKey) ? new ItemInstance(tag.GetCompound(CharmKey)) : ItemInstance.Empty);
    }
}

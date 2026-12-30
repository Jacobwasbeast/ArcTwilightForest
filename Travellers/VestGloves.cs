using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcTwilightForest.Travellers;

internal static class VestGloves
{
    private const string GlovesTag = "Gloves";

    internal static bool AreShown(ItemInstance worn) =>
        worn.GetItem() == TravellersGear.Gloves ||
        worn.GetItem() == TravellersGear.Vest && worn.HasTag() && worn.Tag.GetBoolean(GlovesTag);

    internal static void Join(ItemInstance vest)
    {
        vest.Tag ??= new CompoundTag();
        vest.Tag.PutBoolean(GlovesTag, true);
    }
}

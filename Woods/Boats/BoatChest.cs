using ConsolesForever.Entities.Players;
using ConsolesForever.Entities.Vehicles;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;
using ConsolesForever.Util;

namespace ArcTwilightForest.Woods.Boats;

internal sealed class BoatChest : SimpleContainer
{
    private const int Slots = 27;

    private readonly Boat _boat;

    internal BoatChest(Boat boat, NonNullList<ItemInstance> stored) :
        base(new ItemInstance(boat.GetDropItem()).GetHoverName(), Slots)
    {
        _boat = boat;
        Items = stored;
    }

    internal static NonNullList<ItemInstance> MakeItems() =>
        NonNullList<ItemInstance>.WithSize(Slots, ItemInstance.Empty);

    internal static NonNullList<ItemInstance> Load(CompoundTag tag)
    {
        NonNullList<ItemInstance> items = MakeItems();
        ContainerHelper.LoadAllItems(tag, items);
        return items;
    }

    public override bool StillValid(Player player) => !_boat.Removed && player.ReachesMenu(_boat);
}

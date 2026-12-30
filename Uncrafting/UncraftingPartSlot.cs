using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus.Slots;

namespace ArcTwilightForest.Uncrafting;

internal sealed class UncraftingPartSlot : Slot
{
    private readonly UncraftingMenu _menu;

    internal UncraftingPartSlot(UncraftingMenu menu, UncraftingParts parts, int slot) : base(parts, slot, 0, 0) =>
        _menu = menu;

    public override bool MayPlace(ItemInstance item) => false;

    public override bool MayPickup(Player player) => _menu.CanTakePart(player, ContainerSlot);

    public override ItemInstance OnTake(Player player, ItemInstance item)
    {
        _menu.TakeApart(player);
        return base.OnTake(player, item);
    }
}

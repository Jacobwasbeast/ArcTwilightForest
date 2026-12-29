using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Menus.Slots;

namespace ArcTwilightForest.Uncrafting;

internal sealed class UncraftingResultSlot : ResultSlot
{
    private readonly UncraftingMenu _menu;

    internal UncraftingResultSlot(UncraftingMenu menu, Player player, CraftingContainer grid, ResultContainer result) :
        base(player, grid, result, 0, 0, 0) => _menu = menu;

    public override bool MayPickup(Player player) => UncraftingMenu.CanPay(player, _menu.RecraftingCost);

    public override ItemInstance OnTake(Player player, ItemInstance item)
    {
        if (!_menu.UsesInput)
            return base.OnTake(player, item);
        CheckTakeAchievements(item);
        _menu.Recraft(player);
        return item;
    }
}

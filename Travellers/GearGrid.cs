using ArcTwilightForest.Travellers.Storage;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;

namespace ArcTwilightForest.Travellers;

internal static class GearGrid
{
    internal static bool CanFit(CraftingContainer grid, Upgrade upgrade)
    {
        ItemInstance gear = Find(grid);
        return !gear.IsEmpty() && !upgrade.IsOn(gear) &&
               Upgrades.Count(gear) < ((TravellersItem)gear.GetItem()).UpgradeRoom;
    }

    internal static ItemInstance Assemble(CraftingContainer grid, Upgrade upgrade)
    {
        ItemInstance gear = Find(grid).Copy();
        gear.SetCount(1);
        for (uint i = 0; i < grid.GetContainerSize(); ++i)
            foreach (GearStore store in GearStore.All)
                store.Move(grid.GetItem(i), gear);
        upgrade.Fit(gear);
        return gear;
    }

    private static ItemInstance Find(CraftingContainer grid)
    {
        for (uint i = 0; i < grid.GetContainerSize(); ++i)
            if (grid.GetItem(i).GetItem() is TravellersItem { UpgradeRoom: > 0 })
                return grid.GetItem(i);
        return ItemInstance.Empty;
    }
}

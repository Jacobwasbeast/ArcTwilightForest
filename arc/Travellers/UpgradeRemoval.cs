using ArcTwilightForest.Travellers.Storage;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;

namespace ArcTwilightForest.Travellers;

internal static class UpgradeRemoval
{
    internal static bool Applies(IContainer inputs) =>
        inputs.GetItem(0).GetItem() is TravellersItem || inputs.GetItem(1).GetItem() is TravellersItem;

    internal static void ReturnContents(Player player, IContainer inputs)
    {
        for (uint i = 0; i < 2; ++i)
        {
            ItemInstance gear = inputs.GetItem(i);
            if (gear.GetItem() is not TravellersItem)
                continue;
            foreach (GearStore store in GearStore.All)
                foreach (ItemInstance stored in store.Read(gear).Items)
                    if (!stored.IsEmpty())
                        player.Inventory.PlaceItemBackInInventory(player.Level, stored);
        }
    }

    internal static ItemInstance MakeResult(IContainer inputs)
    {
        ItemInstance first = inputs.GetItem(0);
        ItemInstance second = inputs.GetItem(1);
        if (!first.IsEmpty() && !second.IsEmpty())
            return ItemInstance.Empty;
        ItemInstance gear = first.IsEmpty() ? second : first;
        if (Upgrades.Count(gear) == 0)
            return ItemInstance.Empty;
        ItemInstance bare = gear.Copy();
        foreach (GearStore store in GearStore.All)
            store.Empty(bare);
        Upgrade.RemoveAll(bare);
        return bare;
    }
}

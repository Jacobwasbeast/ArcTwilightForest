using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;

namespace ArcTwilightForest.Travellers;

internal static class UpgradeRemoval
{
    internal static bool Applies(IContainer inputs) =>
        inputs.GetItem(0).GetItem() is TravellersItem || inputs.GetItem(1).GetItem() is TravellersItem;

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
        Upgrade.RemoveAll(bare);
        return bare;
    }
}

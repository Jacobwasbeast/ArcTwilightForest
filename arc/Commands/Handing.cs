using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcTwilightForest.Commands;

internal static class Handing
{
    internal static void Give(Player player, ItemInstance stack)
    {
        if (!player.Inventory.Add(stack))
            player.Drop(stack, false);
    }
}

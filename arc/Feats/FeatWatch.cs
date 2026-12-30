using ArcTwilightForest.Gear;
using ArcTwilightForest.Terrain;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Server.Levels;

namespace ArcTwilightForest.Feats;

internal static class FeatWatch
{
    private const int Interval = 10;

    internal static void Tick(ServerLevel level)
    {
        if (level.GetGameTime() % Interval != 0)
            return;
        bool isForest = level.Dimension.GetDimensionType() == TwilightWorld.Forest;
        foreach (Player player in level.Players)
        {
            SearchBag(player);
            if (!isForest)
                continue;
            ProgressFeats.ForestEntered.Give(player);
            if (level.GetBiome(new BlockPos(player)) == TwilightBiomes.Get(ForestBiome.FinalPlateau))
                ProgressFeats.PlateauReached.Give(player);
        }
    }

    private static void SearchBag(Player player)
    {
        for (uint slot = 0; slot < player.Inventory.GetContainerSize(); ++slot)
        {
            ItemInstance stack = player.Inventory.GetItem(slot);
            if (stack.IsEmpty())
                continue;
            ItemClues.Found.Note(player, stack.GetItem());
            if (stack.GetItem() is ArcticArmourItem armor && armor.HasCustomColor(stack))
                ItemClues.Dyed.Note(player, armor);
        }
    }
}

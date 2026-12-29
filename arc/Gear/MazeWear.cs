using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Gear;

internal static class MazeWear
{
    private const int Wear = 16;

    internal static bool Apply(Level level, Player player, BlockPos pos, BlockState state, BlockEntity blockEntity)
    {
        if (level.IsClientSide || !MazebreakerPickaxeItem.IsMazeStone(state))
            return true;
        ItemInstance tool = player.GetMainHandItem();
        if (!tool.IsEmpty() && tool.IsDamageableItem() && tool.GetItem() is not MazebreakerPickaxeItem)
            tool.HurtAndBreak(Wear, player);
        return true;
    }
}

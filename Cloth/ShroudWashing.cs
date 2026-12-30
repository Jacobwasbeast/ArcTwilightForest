using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Crafting;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Cloth;

internal static class ShroudWashing
{
    internal static InteractionResult Wash(Player player, Level level, InteractionHand hand, HitResult hitResult)
    {
        ItemInstance worn = player.GetItemInHand(hand);
        if (worn.IsEmpty() || !Shroud.IsOn(worn))
            return InteractionResult.Pass;
        BlockPos pos = hitResult.AsBlockPos;
        BlockState state = level.GetBlockState(pos);
        if (state.GetBlock() is not CauldronBlock cauldron ||
            level.GetBlockEntity(pos) is not CauldronBlockEntity contents || contents.PotionId.Length > 0)
            return InteractionResult.Pass;
        int water = state.GetValue(CauldronBlock.Level);
        if (water == 0)
            return InteractionResult.Pass;
        if (level.IsClientSide)
            return InteractionResult.Success;
        Shroud.Clean(worn);
        cauldron.SetWaterLevel(level, pos, state, water - 1);
        cauldron.SpawnCauldronEvent(level, state, pos, LevelEvent.CauldronCleanArmor);
        return InteractionResult.Success;
    }
}

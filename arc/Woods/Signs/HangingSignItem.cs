using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Stats;

namespace ArcTwilightForest.Woods.Signs;

internal sealed class HangingSignItem : SignItem
{
    internal HangingSignItem(Block ceiling, Block bracket) : base(ceiling, bracket)
    {
    }

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        BlockPos place = level.GetBlock(pos).MayReplaceWithPlace(level, pos) ? pos : pos.Relative(direction);
        ItemInstance stack = player.GetItemInHand(hand);
        if (!player.MayUseItemAt(place, direction, stack) || !Standing.MayPlace(level, place))
            return InteractionResult.Fail;
        BlockState state = FindState(player, level, place, direction);
        if (state == null)
            return InteractionResult.Fail;
        if (level.IsClientSide || simulate)
            return InteractionResult.Success;
        level.SetBlock(place, state, Block.UpdateAll | Block.UpdateImmediate, false);
        level.PlaySound(null, place, SoundType.Wood.PlaceSound, SoundSource.Blocks, 1.0f, 1.0f, TwilightSounds.Range);
        if (level.GetBlockEntity(place) is SignBlockEntity sign &&
            BlockItem.UpdateCustomBlockEntityTag(level, player, place, stack))
            player.OpenTextEdit(sign);
        player.AwardStat(GenericStats.BlocksPlaced(state.GetBlock()), GenericStats.ParamBlocksPlaced(state, 1));
        stack.Shrink(1);
        return InteractionResult.Success;
    }

    private BlockState FindState(Player player, Level level, BlockPos pos, Direction clicked)
    {
        BlockState hung = ((CeilingHangingSignBlock)Standing).FindState(level, pos, player);
        BlockState bracketed = ((WallHangingSignBlock)Wall).FindState(level, pos, player, clicked);
        return clicked == Direction.Down ? hung ?? bracketed : bracketed ?? hung;
    }
}

using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Woods.Signs;

internal abstract class HangingSignBlock : SignBlock
{
    internal abstract float GetTurn(BlockState state);

    internal abstract DirectionAxis GetAxis(BlockState state);

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (direction == Direction.Down && player.GetItemInHand(hand).GetItem() is HangingSignItem)
            return false;
        return base.Use(level, pos, state, player, hand, direction, hitX, hitY, hitZ, clientSide);
    }
}

using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Building;

public abstract class FloorOrWallItem : BlockItem
{
    private const float TurnsPerDegree = 16.0f / 360.0f;
    private const int LastTurn = 15;

    private readonly Block _floor;
    private readonly Block _wall;

    protected FloorOrWallItem(Block floor, Block wall) : base(floor)
    {
        _floor = floor;
        _wall = wall;
    }

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        if (direction == Direction.Down)
            return InteractionResult.Fail;
        BlockPos place = level.GetBlock(pos).MayReplaceWithPlace(level, pos) ? pos : pos.Relative(direction);
        ItemInstance held = player.GetItemInHand(hand);
        if (held.IsEmpty() || !player.MayUseItemAt(place, direction, held) ||
            !level.MayPlace(_floor, place, false, direction, null))
            return InteractionResult.Fail;
        if (simulate || level.IsClientSide)
            return InteractionResult.Success;
        BlockState state = direction == Direction.UP
            ? _floor.DefaultBlockState.SetValue(SkullBlock.Rotation,
                Mth.Floor(player.YRot * TurnsPerDegree + 0.5) & LastTurn)
            : _wall.DefaultBlockState.SetValue(HorizontalDirectionalBlock.Facing, direction);
        level.SetBlock(place, Adjust(state, held), Block.UpdateAll | Block.UpdateImmediate, false);
        Finish(level, place, held);
        held.Shrink(1);
        return InteractionResult.Success;
    }

    private protected virtual BlockState Adjust(BlockState state, ItemInstance held) => state;

    private protected abstract void Finish(Level level, BlockPos pos, ItemInstance held);
}

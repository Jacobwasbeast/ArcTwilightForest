using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Ropes;

public sealed class RopeItem : BlockItem
{
    private const int Reach = 7;
    private const float PlacePitch = 0.8f;

    private readonly RopeBlock _rope;

    internal RopeItem(RopeBlock rope) : base(rope) => _rope = rope;

    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData) => StringId.TooltipsPlace;

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        if (level.GetBlock(pos) != _rope)
        {
            BlockPos next = pos.Relative(direction);
            if (level.GetBlock(next) != _rope)
                return base.UseOn(player, level, pos, hand, direction, hitX, hitY, hitZ, simulate);
            pos = next;
        }

        Direction forward = PickForward(player, level, pos, direction);
        if (forward == null || !FindGap(level, pos, forward, out BlockPos gap))
            return InteractionResult.Fail;
        ItemInstance stack = player.GetItemInHand(hand);
        if (stack.IsEmpty() || !player.MayUseItemAt(gap, forward, stack))
            return InteractionResult.Fail;
        if (!simulate)
            Extend(player, level, gap, forward, stack);
        return InteractionResult.Success;
    }

    private void Extend(Player player, Level level, BlockPos gap, Direction forward, ItemInstance stack)
    {
        BlockState state = level.GetBlockState(gap);
        state = state.GetBlock() == _rope
            ? state.SetValue(RopeBlock.Along(forward), true)
            : _rope.Stretch(forward);
        if (!level.SetBlock(gap, state, Block.UpdateAll | Block.UpdateImmediate, false))
            return;
        SoundType sound = _rope.GetSoundType();
        level.PlaySound(player, gap, sound.PlaceSound, SoundSource.Blocks, (sound.Volume + 1.0f) * 0.5f,
            sound.Pitch * PlacePitch, 16.0f);
        stack.Shrink(1);
    }

    private bool FindGap(Level level, BlockPos pos, Direction forward, out BlockPos gap)
    {
        gap = pos;
        for (int sideways = 0; sideways < Reach && gap.Y >= 0;)
        {
            BlockState state = level.GetBlockState(gap);
            if (state.GetBlock() != _rope)
                return state.GetBlock().MayReplaceWithPlace(level, gap) && _rope.CanHang(level, gap,
                    _rope.Stretch(forward));
            if (!state.GetValue(RopeBlock.Along(forward)))
                return true;
            gap = gap.Relative(forward);
            if (forward.Axis.IsHorizontal())
                ++sideways;
        }

        return false;
    }

    private Direction PickForward(Player player, Level level, BlockPos pos, Direction side)
    {
        if (_rope.Holds(level, pos.Relative(side), side))
            return side == Direction.UP ? Direction.Down : side;
        Direction back = side.GetOpposite();
        if (_rope.Holds(level, pos.Relative(back), back))
            return back == Direction.UP ? Direction.Down : back;
        BlockState state = level.GetBlockState(pos);
        if (state.GetValue(RopeBlock.Along(Direction.Down)))
            return Direction.Down;
        Direction ahead = player.GetDirection();
        if (player.IsSneaking())
            ahead = ahead.GetOpposite();
        return FindRoom(level, pos, state, ahead) ?? FindRoom(level, pos, state, ahead.GetClockWise());
    }

    private Direction FindRoom(Level level, BlockPos pos, BlockState state, Direction ahead)
    {
        if (!state.GetValue(RopeBlock.Along(ahead)))
            return null;
        if (HasRoom(level, pos.Relative(ahead)))
            return ahead;
        Direction back = ahead.GetOpposite();
        return HasRoom(level, pos.Relative(back)) ? back : null;
    }

    private bool HasRoom(Level level, BlockPos pos)
    {
        Block block = level.GetBlock(pos);
        return block == _rope || block.MayReplaceWithPlace(level, pos);
    }
}

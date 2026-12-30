using ArcTwilightForest.Building;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Threads;

public sealed class RedThreadItem : BlockItem
{
    private const float PlacePitch = 0.8f;

    internal RedThreadItem(Block thread) : base(thread)
    {
    }

    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData) => StringId.TooltipsPlace;

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        bool isJoining = CanEnter(level, pos);
        BlockPos target = isJoining ? pos : pos.Relative(direction);
        ItemInstance stack = player.GetItemInHand(hand);
        if (stack.IsEmpty() || !CanEnter(level, target) || !player.MayUseItemAt(target, direction, stack))
            return InteractionResult.Fail;
        BlockState current = level.GetBlockState(target);
        if (current.GetBlock() != Block)
            current = Block.DefaultBlockState;
        Direction side = RedThreadBlock.FindWall(level, target, current, isJoining ? null : direction.GetOpposite(),
            player.GetLookAngle());
        if (side == null)
            return InteractionResult.Fail;
        if (!simulate)
            Place(player, level, target, SideFlags.With(current, side, true), stack);
        return InteractionResult.Success;
    }

    private void Place(Player player, Level level, BlockPos pos, BlockState state, ItemInstance stack)
    {
        if (!level.SetBlock(pos, state, Block.UpdateAll | Block.UpdateImmediate, false))
            return;
        SoundType sound = Block.GetSoundType();
        level.PlaySound(player, pos, sound.PlaceSound, SoundSource.Blocks, (sound.Volume + 1.0f) * 0.5f,
            sound.Pitch * PlacePitch, TwilightSounds.Range);
        stack.Shrink(1);
    }

    private bool CanEnter(Level level, BlockPos pos)
    {
        Block block = level.GetBlock(pos);
        return block == Block || block.MayReplaceWithPlace(level, pos);
    }
}

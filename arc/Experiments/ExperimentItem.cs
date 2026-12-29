using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Food;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Experiments;

public sealed class ExperimentItem : FoodItem
{
    private readonly ExperimentBlock _block;

    internal ExperimentItem(ExperimentBlock block)
        : base(ExperimentBlock.Nutrition, ExperimentBlock.Saturation, false) => _block = block;

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        BlockState clicked = level.GetBlockState(pos);
        if (clicked.GetBlock() == _block || player.IsSneaking())
            return InteractionResult.Pass;
        BlockPos target = clicked.GetBlock().MayReplaceWithPlace(level, pos) ? pos : pos.Relative(direction);
        ItemInstance stack = player.GetItemInHand(hand);
        if (!player.MayUseItemAt(target, direction, stack) || !_block.MayPlace(level, target))
            return InteractionResult.Pass;
        if (simulate)
            return InteractionResult.Success;
        level.SetBlock(target, _block.DefaultBlockState, Block.UpdateAll | Block.UpdateImmediate, false);
        level.PlaySound(player, target, SoundType.Cloth.PlaceSound, SoundSource.Blocks, 1.0f, 1.0f, 16.0f);
        if (!player.Abilities.Instabuild)
            stack.Shrink(1);
        return InteractionResult.Success;
    }
}

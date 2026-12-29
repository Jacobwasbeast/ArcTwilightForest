using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Liquids;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Water;

public class FloatingPlantItem : BlockItem
{
    private const float SoundRange = 16.0f;

    internal FloatingPlantItem(Block block) : base(block)
    {
    }

    public sealed override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        return InteractionResult.Pass;
    }

    public sealed override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        ItemInstance stack = player.GetItemInHand(hand);
        if (!FindWater(level, player, stack, out BlockPos water))
            return new InteractionResultHolder(InteractionResult.Fail, stack);
        Place(level, player, water.Above());
        level.PlaySound(player, water, SoundEvents.WaterlilyPlace, SoundSource.Blocks, 1.0f, 1.0f, SoundRange);
        if (!player.Abilities.Instabuild)
            stack.Shrink(1);
        return new InteractionResultHolder(InteractionResult.Success, stack);
    }

    public sealed override bool TestUse(Level level, Player player, InteractionHand hand)
    {
        return FindWater(level, player, player.GetItemInHand(hand), out _);
    }

    public sealed override string GetUseTooltip(ItemTooltipDataHolder tooltipData)
    {
        return TestUse(tooltipData.Level, tooltipData.Player, InteractionHand.MainHand) ? StringId.TooltipsPlace : null;
    }

    protected virtual bool CanCover(Level level, Player player, ItemInstance stack, BlockPos water, Direction side)
    {
        if (!level.MayInteract(player, water, Block) || !player.MayUseItemAt(water.Relative(side), side, stack))
            return false;
        BlockState state = level.GetBlockState(water);
        Material material = state.GetMaterial();
        return level.IsEmptyBlock(water.Above()) &&
               (material == Material.Ice || material == Material.Water && state.GetValue(LiquidBlock.Level) == 0);
    }

    protected virtual void Place(Level level, Player player, BlockPos pos)
    {
        level.SetBlock(pos, Block.DefaultBlockState, Block.UpdateAll | Block.UpdateImmediate, false);
    }

    private bool FindWater(Level level, Player player, ItemInstance stack, out BlockPos water)
    {
        water = BlockPos.Zero;
        HitResult hit = GetPlayerPOVHitResult(level, player, true);
        if (hit == null || hit.Type != HitResultType.Block)
            return false;
        water = hit.AsBlockPos;
        return CanCover(level, player, stack, water, hit.Direction);
    }
}

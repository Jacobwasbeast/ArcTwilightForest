using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Plants;

public sealed class FallenLeavesItem : BlockItem
{
    private const float SoundRange = 16.0f;

    internal FallenLeavesItem(Block block) : base(block)
    {
    }

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        return InteractionResult.Pass;
    }

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        ItemInstance stack = player.GetItemInHand(hand);
        if (!FindPlace(level, player, stack, out BlockPos pos, out BlockState leaves))
            return new InteractionResultHolder(InteractionResult.Fail, stack);
        level.SetBlock(pos, leaves, Block.UpdateAll | Block.UpdateImmediate, false);
        SoundType sound = Block.GetSoundType();
        level.PlaySound(player, pos, sound.PlaceSound, SoundSource.Blocks, (sound.Volume + 1.0f) * 0.5f,
            sound.Pitch * 0.8f, SoundRange);
        if (!player.Abilities.Instabuild)
            stack.Shrink(1);
        return new InteractionResultHolder(InteractionResult.Success, stack);
    }

    public override bool TestUse(Level level, Player player, InteractionHand hand)
    {
        return FindPlace(level, player, player.GetItemInHand(hand), out _, out _);
    }

    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData)
    {
        return TestUse(tooltipData.Level, tooltipData.Player, InteractionHand.MainHand) ? StringId.TooltipsPlace : null;
    }

    private bool FindPlace(Level level, Player player, ItemInstance stack, out BlockPos pos, out BlockState leaves)
    {
        pos = BlockPos.Zero;
        leaves = null;
        HitResult hit = GetPlayerPOVHitResult(level, player, true);
        if (hit == null || hit.Type != HitResultType.Block)
            return false;
        pos = hit.AsBlockPos;
        BlockState state = level.GetBlockState(pos);
        if (state.GetBlock() != Block)
        {
            pos = state.GetMaterial() == Material.Water ? pos.Above() : pos.Relative(hit.Direction);
            state = level.GetBlockState(pos);
        }

        if (!level.MayInteract(player, pos, Block) || !player.MayUseItemAt(pos, hit.Direction, stack))
            return false;
        if (state.GetBlock() == Block)
        {
            int layers = state.GetValue(FallenLeavesBlock.Layers);
            if (layers == FallenLeavesBlock.MostLayers || !ForestPlantBlock.HasSolidTop(level, pos.Below()))
                return false;
            leaves = state.SetValue(FallenLeavesBlock.Layers, layers + 1);
            return true;
        }

        leaves = Block.DefaultBlockState;
        return state.GetMaterial() != Material.Water && level.MayPlace(Block, pos, false, Direction.UP, null);
    }
}

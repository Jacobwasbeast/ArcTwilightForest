using ArcTwilightForest.Candles;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Ominous;

public sealed class ExanimateEssenceItem : Item
{
    private const float WhooshVolume = 1.5f;
    private const float WhooshPitch = 0.75f;
    private const float WhooshRange = 0.2f;

    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData) => StringId.TooltipsUse;

    public override Rarity GetRarity(ItemInstance itemInstance) => Rarity.Uncommon;

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        BlockState state = level.GetBlockState(pos);
        BlockState changed;
        if (state.GetBlock() is CandleBlock candle && state.GetValue(CandleBlock.Lit))
        {
            changed = candle.Colour.Ominous.DefaultBlockState.SetValue(CandleStackBlock.Candles,
                state.GetValue(CandleStackBlock.Candles));
        }
        else
        {
            pos = pos.Relative(direction);
            changed = TwilightOminous.Fire.DefaultBlockState;
            if (!level.IsEmptyBlock(pos) && !level.GetBlock(pos).MayReplaceWithPlace(level, pos) ||
                !TwilightOminous.Fire.CanSurvive(level, pos, changed))
                return InteractionResult.Fail;
        }

        ItemInstance essence = player.GetItemInHand(hand);
        if (!player.MayUseItemAt(pos, direction, essence))
            return InteractionResult.Fail;
        if (simulate || level.IsClientSide)
            return InteractionResult.Success;
        level.SetBlockAndUpdate(pos, changed);
        Random random = level.Random;
        level.PlaySound(null, pos, TwilightSounds.OminousWhoosh, SoundSource.Blocks, WhooshVolume,
            (random.NextFloat() - random.NextFloat()) * WhooshRange + WhooshPitch, TwilightSounds.Range);
        if (changed.GetBlock() is OminousCandleBlock)
            CandleFlames.Burst(level, pos, CandleLayout.GetFlames(changed.GetValue(CandleStackBlock.Candles)),
                CandleFlames.Ominous);
        essence.Shrink(1);
        return InteractionResult.Success;
    }
}

using ArcTwilightForest.Feats;
using ArcTwilightForest.Soil;
using ArcTwilightForest.Sounds;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Beanstalk;

public sealed class MagicBeansItem : Item
{
    private const float Volume = 4.0f;

    internal MagicBeansItem()
    {
    }

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        BlockPos above = pos.Above();
        if (level.GetBlock(pos) is not UberousSoilBlock || !level.IsEmptyBlock(above))
            return InteractionResult.Pass;
        if (level.IsClientSide || simulate)
            return InteractionResult.Success;
        player.GetItemInHand(hand).Shrink(1);
        level.SetBlockAndUpdate(above, TwilightBeanstalk.Sprout.DefaultBlockState);
        ProgressFeats.BeansPlanted.Give(player);
        level.PlaySound(null, pos, TwilightSounds.BeanstalkGrow, SoundSource.Blocks, Volume, 1.0f,
            TwilightSounds.Range * Volume);
        return InteractionResult.Success;
    }
}

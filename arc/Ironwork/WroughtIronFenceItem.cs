using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Ironwork;

public sealed class WroughtIronFenceItem : BlockItem
{
    private const float Volume = 0.35f;
    private const float LowestPitch = 0.75f;
    private const float PitchRange = 0.1f;

    private readonly WroughtIronFenceBlock _fence;

    internal WroughtIronFenceItem(WroughtIronFenceBlock fence) : base(fence) => _fence = fence;

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        BlockState state = level.GetBlockState(pos);
        BlockPos above = pos.Above();
        if (!player.IsSneaking() || state.GetBlock() != _fence || level.GetBlock(above) == _fence)
            return base.UseOn(player, level, pos, hand, direction, hitX, hitY, hitZ, simulate);
        if (simulate)
            return InteractionResult.Success;
        bool capped = WroughtIronFenceBlock.IsCapped(state);
        if (capped || level.GetBlock(above).MayReplaceWithPlace(level, above))
            level.SetBlockAndUpdate(pos, _fence.SetCapped(state, !capped));
        level.PlaySound(null, pos, TwilightSounds.FenceCap, SoundSource.Blocks, Volume,
            level.Random.NextFloat() * PitchRange + LowestPitch, TwilightSounds.Range);
        return InteractionResult.Success;
    }
}

using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Jets;

public sealed class EncasedFireJetBlock : FireJetBlock
{
    private const float Volume = 0.3f;
    private const float Pitch = 0.6f;

    internal EncasedFireJetBlock() : base(Material.Wood, MaterialColor.Sand)
    {
    }

    internal override JetPhase PhaseAfterFlame => JetPhase.Timeout;

    public override void RandomTick(Level level, BlockPos pos, BlockState state, Random random)
    {
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (level.IsClientSide)
            return;
        JetPhase phase = state.GetValue(Phase);
        bool isPowered = level.HasNeighborSignal(pos);
        if (phase == JetPhase.Idle && isPowered)
        {
            level.SetBlockAndUpdate(pos, state.SetValue(Phase, JetPhase.Popping));
            level.PlaySound(null, pos, TwilightSounds.JetStart, SoundSource.Blocks, Volume, Pitch,
                TwilightSounds.Range);
        }
        else if (phase == JetPhase.Timeout && !isPowered)
        {
            level.SetBlockAndUpdate(pos, state.SetValue(Phase, JetPhase.Idle));
        }
    }
}

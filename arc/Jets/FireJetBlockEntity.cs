using Arc.Api.Util;
using ArcTwilightForest.Combat;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Jets;

public sealed class FireJetBlockEntity : BlockEntity, ITickable
{
    private const int PoppingTicks = 80;
    private const int PopRate = 20;
    private const int FlameTicks = 60;
    private const int BurnRate = 5;
    private const int BurnSeconds = 15;
    private const float Burn = 2.0f;
    private const double Reach = 2.0;
    private const double Height = 5.0;

    private int _ticks;

    public override ulong GetType() => TwilightJets.JetType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new FireJetBlockEntity();
        Clone(copy);
        return copy;
    }

    public override void Tick()
    {
        BlockState state = Level.GetBlockState(Pos);
        if (state.GetBlock() is not FireJetBlock jet)
            return;
        JetPhase phase = state.GetValue(FireJetBlock.Phase);
        if (phase == JetPhase.Popping)
            Pop(state);
        else if (phase == JetPhase.Flame)
            Flame(state, jet);
        else
            _ticks = 0;
    }

    private void Pop(BlockState state)
    {
        if (++_ticks >= PoppingTicks)
        {
            Enter(state, JetPhase.Flame);
            return;
        }

        if (_ticks % PopRate != 0)
            return;
        if (Level.IsClientSide)
        {
            JetSparks.Pop(Level, Pos);
            return;
        }

        Random random = Level.Random;
        Level.PlaySound(null, Pos, TwilightSounds.JetPop, SoundSource.Blocks, 0.2f + random.NextFloat() * 0.2f,
            0.9f + random.NextFloat() * 0.15f, TwilightSounds.Range);
    }

    private void Flame(BlockState state, FireJetBlock jet)
    {
        if (++_ticks > FlameTicks)
            Enter(state, jet.PhaseAfterFlame);
        else if (Level.IsClientSide)
            JetSparks.Flame(Level, Pos, _ticks);
        else if (_ticks % BurnRate == 0)
            BurnAbove();
    }

    private void Enter(BlockState state, JetPhase phase)
    {
        _ticks = 0;
        if (!Level.IsClientSide)
            Level.SetBlockAndUpdate(Pos, state.SetValue(FireJetBlock.Phase, phase));
    }

    private void BurnAbove()
    {
        var column = new AABB(Pos.X + 0.5 - Reach, Pos.Y + 0.5, Pos.Z + 0.5 - Reach, Pos.X + 0.5 + Reach,
            Pos.Y + 0.5 + Height, Pos.Z + 0.5 + Reach);
        foreach (Entity entity in Level.GetEntitiesOfClass(typeof(Entity), column))
        {
            if (entity.IsFireImmune())
                continue;
            entity.Hurt(TwilightDamage.FireJet, Burn);
            entity.SetSecondsOnFire(BurnSeconds);
        }
    }
}

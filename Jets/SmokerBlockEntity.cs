using Arc.Api.Util;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;

namespace ArcTwilightForest.Jets;

public sealed class SmokerBlockEntity : BlockEntity, ITickable
{
    private const int SmokeRate = 4;

    private int _ticks;

    public override ulong GetType() => TwilightJets.SmokerType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new SmokerBlockEntity();
        Clone(copy);
        return copy;
    }

    public override void Tick()
    {
        if (!Level.IsClientSide || ++_ticks % SmokeRate != 0)
            return;
        BlockState state = Level.GetBlockState(Pos);
        if (state.GetBlock() is SmokerBlock smoker && smoker.IsSmoking(state))
            JetSparks.Smoke(Level, Pos, _ticks);
    }
}

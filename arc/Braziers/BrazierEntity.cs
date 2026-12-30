using Arc.Api.Util;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcTwilightForest.Braziers;

public sealed class BrazierEntity : BlockEntity, ITickable
{
    private const float SmokeSpread = 0.4f;
    private const float SmokeMargin = 0.3f;
    private const float SmokeHeight = 0.9f;
    private const double SmokeSpeed = 0.05;

    public override ulong GetType() => TwilightBraziers.Type.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new BrazierEntity();
        Clone(copy);
        return copy;
    }

    public override void Tick()
    {
        if (!Level.IsClientSide)
            return;
        BlockState state = Level.GetBlockState(Pos);
        if (state.GetBlock() is not BrazierBlock || !BrazierBlock.IsTop(state))
            return;
        BrazierLight light = state.GetValue(BrazierLight.Property);
        if (light.IsLit && Level.GetGameTime() % light.SmokeInterval == 0)
            Level.AddParticle(ParticleType.ParticleSmoke, Pos.X + Scatter(), Pos.Y + SmokeHeight, Pos.Z + Scatter(),
                0.0, SmokeSpeed, 0.0, System.Array.Empty<int>());
    }

    private float Scatter() => Level.Random.NextFloat() * SmokeSpread + SmokeMargin;
}

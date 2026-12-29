using ArcTwilightForest.Frost;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Bows;

public sealed class IceArrow : ForestArrow
{
    private const int ChillTicks = 200;
    private const int ChillLevel = 2;

    private static readonly int[] s_snow = new int[1];

    public IceArrow(Level level) : base(level)
    {
    }

    internal IceArrow(Level level, LivingEntity owner, Arrow plain) : base(level, owner, plain)
    {
    }

    public override ulong GetType() => TwilightBows.IceArrowType.GetGameType();

    public override void Tick()
    {
        base.Tick();
        if (!Level.IsClientSide || InGround)
            return;
        s_snow[0] = Block.GetStateId(Blocks.Snow.DefaultBlockState);
        Trail(ParticleType.ParticleFallingDust, s_snow);
    }

    public override void DoPostHurtEffects(LivingEntity entity)
    {
        base.DoPostHurtEffects(entity);
        if (!Level.IsClientSide)
            Chill.Apply(entity, ChillTicks, ChillLevel);
    }
}

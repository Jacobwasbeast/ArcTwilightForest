using ArcTwilightForest.Gear;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Bows;

public abstract class ForestArrow : Arrow
{
    protected const int TrailCount = 4;

    private readonly Arrow _plain;

    protected ForestArrow(Level level) : base(level) => FjDerivedCtorCalls();

    protected ForestArrow(Level level, LivingEntity owner, Arrow plain) : base(level, owner)
    {
        _plain = plain;
        FjDerivedCtorCalls();
    }

    public override ItemInstance GetPickupItem() => _plain?.GetPickupItem() ?? new ItemInstance(Items.Arrow);

    public override void DoPostHurtEffects(LivingEntity entity)
    {
        _plain?.DoPostHurtEffects(entity);
        base.DoPostHurtEffects(entity);
    }

    public override bool OnHit(HitResult result)
    {
        if (Parrying.FindBlocker(this, result) is not { } blocker)
            return base.OnHit(result);
        Parrying.Deflect(this, blocker);
        Owner = blocker;
        return false;
    }

    protected void Trail(ParticleType particle, int[] data)
    {
        for (int i = 0; i < TrailCount; ++i)
            Level.AddParticle(particle, X + Xd * i / TrailCount, Y + Yd * i / TrailCount, Z + Zd * i / TrailCount,
                -Xd, 0.2 - Yd, -Zd, data);
    }
}

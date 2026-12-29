using System;
using ArcTwilightForest.Mobs.Bosses.Necromancy;
using ArcTwilightForest.Scepters;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Projectiles;

public abstract class ReturnableBolt : ForestProjectile
{
    internal const float ReturnSpeed = 1.5f;
    private const float ReturnSpread = 0.1f;
    private const float PickRadius = 1.0f;
    private const int TrailCount = 5;
    private const double TrailSpread = 0.25;
    private const int CrumbCount = 8;
    private const double CrumbSpread = 0.05;
    private const double CrumbRise = 0.2;

    protected ReturnableBolt(Level level) : base(level)
    {
    }

    protected ReturnableBolt(Level level, LivingEntity owner) : base(level, owner)
    {
    }

    public override bool IsPickable() => true;

    public override float GetPickRadius() => PickRadius;

    public override void Tick()
    {
        base.Tick();
        if (!Level.IsClientSide)
            return;
        for (int i = 0; i < TrailCount; ++i)
            MagicDust.Add(Level, X + Scatter(TrailSpread), Y + Scatter(TrailSpread), Z + Scatter(TrailSpread),
                MagicDust.Shade(Random, 0.17f, 0.80f, 0.69f));
    }

    public override bool Hurt(DamageSource source, float amount)
    {
        base.Hurt(source, amount);
        if (Level.IsClientSide || source.GetEntity() is not { } attacker)
            return false;
        Vec3 look = attacker.GetLookAngle();
        Shoot(look.X, look.Y, look.Z, ReturnSpeed, ReturnSpread);
        if (source.GetDirectEntity() is LivingEntity striker)
            Owner = striker;
        return true;
    }

    protected override bool CanHit(Entity target) => target is not (ReturnableBolt or LichBomb);

    protected override void HitBlock(HitResult wall) => Burst();

    protected void Crumble(ParticleType crumb, int[] data)
    {
        for (int i = 0; i < CrumbCount; ++i)
            Level.AddParticle(crumb, X, Y, Z, Random.NextGaussian() * CrumbSpread, Random.NextDouble() * CrumbRise,
                Random.NextGaussian() * CrumbSpread, data);
    }
}

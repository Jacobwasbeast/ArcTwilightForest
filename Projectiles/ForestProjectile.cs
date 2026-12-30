using System;
using ArcTwilightForest.Gear;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Projectiles;

public abstract class ForestProjectile : ThrowableProjectile
{
    private const double LobArc = 0.2;

    protected ForestProjectile(Level level) : base(level) => FjDerivedCtorCalls();

    protected ForestProjectile(Level level, LivingEntity owner) : base(level, owner) => FjDerivedCtorCalls();

    protected virtual bool CanBeParried => true;

    internal void LobAt(LivingEntity target, double drop, float speed, float spread)
    {
        double x = target.X - X;
        double z = target.Z - Z;
        double arc = Math.Sqrt(x * x + z * z) * LobArc;
        Shoot(x, target.Y + target.GetEyeHeight() - drop - Y + arc, z, speed, spread);
    }

    public sealed override bool OnHit(HitResult result)
    {
        if (result.Entity is { } target &&
            (!CanHit(target) || (target is IShotDeflector deflector && deflector.Deflects(this))))
            return false;
        if (CanBeParried && Parrying.FindBlocker(this, result) is { } blocker)
        {
            Parrying.Deflect(this, blocker);
            Owner = blocker;
            return false;
        }

        IProjectile.OnHit(this, result);
        if (result.Entity != null)
            HitEntity(result.Entity);
        else
            HitBlock(result);
        return true;
    }

    public override void HandleEntityEvent(byte @event, int data)
    {
        if (@event == (byte)EntityEvent.Death)
            ShowBurst();
        else
            base.HandleEntityEvent(@event, data);
    }

    protected virtual bool CanHit(Entity target) => true;

    protected virtual void HitEntity(Entity target)
    {
    }

    protected virtual void HitBlock(HitResult wall)
    {
    }

    protected virtual void ShowBurst()
    {
    }

    protected void Burst()
    {
        if (Level.IsClientSide)
            return;
        Level.BroadcastEntityEvent(this, (byte)EntityEvent.Death, 0);
        Remove();
    }

    protected void Trail(ParticleType particle, double spread, double lift, int count)
    {
        for (int i = 0; i < count; ++i)
            Level.AddParticle(particle, X + Scatter(spread), Y + lift + Scatter(spread), Z + Scatter(spread), 0.0, 0.0,
                0.0, Array.Empty<int>());
    }

    protected double Scatter(double spread) => spread * (Random.NextDouble() - Random.NextDouble());
}

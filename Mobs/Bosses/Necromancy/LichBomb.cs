using System;
using ArcTwilightForest.Combat;
using ArcTwilightForest.Projectiles;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs.Bosses.Necromancy;

public sealed class LichBomb : ForestProjectile
{
    private const float Weight = 0.001f;
    private const float PickRadius = 1.0f;
    private const float BlastRadius = 2.0f;
    private const double TrailSpread = 0.5;
    private const double TrailDrift = -0.25;

    private bool _isSpent;

    public LichBomb(Level level) : base(level)
    {
    }

    internal LichBomb(Level level, LivingEntity owner) : base(level, owner)
    {
    }

    public override ulong GetType() => TwilightLich.BombType.GetGameType();

    public override float GetGravity() => Weight;

    public override bool IsOnFire() => true;

    public override bool IsPickable() => true;

    public override float GetPickRadius() => PickRadius;

    public override void Tick()
    {
        base.Tick();
        if (!Level.IsClientSide)
            return;
        double x = Scatter(TrailSpread) + Xd;
        double y = Scatter(TrailSpread) + Yd;
        double z = Scatter(TrailSpread) + Zd;
        Level.AddParticle(ParticleType.ParticleFlame, X - x, Y - y, Z - z, x * TrailDrift, y * TrailDrift,
            z * TrailDrift, Array.Empty<int>());
    }

    public override bool Hurt(DamageSource source, float amount)
    {
        base.Hurt(source, amount);
        if (source.GetDirectEntity() == null)
            return false;
        if (!source.Explosion)
            Explode();
        return true;
    }

    protected override bool CanHit(Entity target)
    {
        return target is not (ReturnableBolt or LichBomb) &&
               !(target is Lich lich && (lich.IsVanished || GetOwner() is not Player));
    }

    protected override void HitEntity(Entity target) => Explode();

    protected override void HitBlock(HitResult wall) => Explode();

    private void Explode()
    {
        if (Level.IsClientSide || _isSpent)
            return;
        _isSpent = true;
        var blast = new Explosion(Level, this, X, Y, Z, BlastRadius, false, false, false, false, false, -1.0f, false);
        blast.SetDamageSource(ForestStrike.Bomb(this, GetOwner()));
        Level.RunExplosion(blast);
        Remove();
    }
}

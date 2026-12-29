using System;
using ArcTwilightForest.Combat;
using ArcTwilightForest.Projectiles;
using ArcTwilightForest.Sounds;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Scepters;

public sealed class TwilightBolt : ForestProjectile
{
    private const float Speed = 1.5f;
    private const float Weight = 0.003f;
    private const float Power = 6.0f;
    private const float ReturnSpread = 0.1f;
    private const float PickRadius = 1.0f;
    private const int TrailCount = 5;
    private const double TrailSpread = 0.25;
    private const int OrbCount = 8;
    private const double OrbSpread = 0.05;
    private const double OrbRise = 0.2;

    public TwilightBolt(Level level) : base(level)
    {
    }

    internal TwilightBolt(Level level, LivingEntity owner) : base(level, owner) =>
        ShootFromRotation(owner, owner.XRot, owner.YRot, 0.0f, Speed, 1.0f);

    public override ulong GetType() => TwilightScepters.BoltType.GetGameType();

    public override bool IsPickable() => true;

    public override float GetPickRadius() => PickRadius;

    public override float GetGravity() => Weight;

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
        Shoot(look.X, look.Y, look.Z, Speed, ReturnSpread);
        if (source.GetDirectEntity() is LivingEntity striker)
            Owner = striker;
        return true;
    }

    protected override void HitEntity(Entity target)
    {
        if (Level.IsClientSide)
            return;
        if (target is LivingEntity)
            target.Hurt(ForestStrike.Twilight(this, GetOwner()), Power);
        Level.PlaySound(null, target.X, target.Y, target.Z, TwilightSounds.TwilightHit,
            GetOwner()?.GetSoundSource() ?? SoundSource.Players, 1.0f, 1.0f, TwilightSounds.Range);
        Burst();
    }

    protected override void HitBlock(HitResult wall) => Burst();

    protected override void ShowBurst()
    {
        for (int i = 0; i < OrbCount; ++i)
            Level.AddParticle(TwilightScepters.Orb, X, Y, Z, Random.NextGaussian() * OrbSpread,
                Random.NextDouble() * OrbRise, Random.NextGaussian() * OrbSpread, Array.Empty<int>());
    }
}

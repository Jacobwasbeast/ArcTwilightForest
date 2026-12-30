using System;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Projectiles;

public sealed class SlimeBlob : ForestProjectile
{
    private const float Fall = 0.006f;
    private const double TrailSpread = 0.125;
    private const int TrailCount = 2;
    private const float Damage = 4.0f;
    private const int Drops = 8;
    private const double DropSpread = 0.05;
    private const double DropLift = 0.2;

    public SlimeBlob(Level level) : base(level) =>
        SetSize(TwilightProjectiles.SmallWidth, TwilightProjectiles.SmallWidth);

    internal SlimeBlob(Level level, LivingEntity owner) : base(level, owner) =>
        SetSize(TwilightProjectiles.SmallWidth, TwilightProjectiles.SmallWidth);

    public override ulong GetType() => TwilightProjectiles.SlimeBlobType.GetGameType();

    public override float GetGravity() => Fall;

    public override void Tick()
    {
        base.Tick();
        if (Level.IsClientSide)
            Trail(ParticleType.ParticleSlime, TrailSpread, 0.0, TrailCount);
    }

    public override bool Hurt(DamageSource source, float damage)
    {
        base.Hurt(source, damage);
        Splat();
        return true;
    }

    protected override void HitBlock(HitResult wall) => Splat();

    protected override void HitEntity(Entity target)
    {
        if (!Level.IsClientSide && target is LivingEntity)
            target.Hurt(DamageSource.CreateThrown(this, GetOwner()), Damage);
        Splat();
    }

    protected override void ShowBurst()
    {
        for (int i = 0; i < Drops; ++i)
            Level.AddParticle(ParticleType.ParticleSlime, X, Y, Z, Random.NextGaussian() * DropSpread,
                Random.NextDouble() * DropLift, Random.NextGaussian() * DropSpread, Array.Empty<int>());
    }

    private void Splat()
    {
        if (!Level.IsClientSide)
            PlaySound(SoundEvents.SlimeSquish, 1.0f, 1.0f / (Random.NextFloat() * 0.4f + 0.8f));
        Burst();
    }
}

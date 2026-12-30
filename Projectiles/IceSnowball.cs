using ArcTwilightForest.Combat;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Projectiles;

public sealed class IceSnowball : ForestProjectile
{
    private const float Fall = 0.006f;
    private const double TrailSpread = 0.125;
    private const int TrailCount = 2;
    private const float Damage = 2.0f;
    private const int Flakes = 8;

    public IceSnowball(Level level) : base(level) =>
        SetSize(TwilightProjectiles.SmallWidth, TwilightProjectiles.SmallWidth);

    internal IceSnowball(Level level, LivingEntity owner) : base(level, owner) =>
        SetSize(TwilightProjectiles.SmallWidth, TwilightProjectiles.SmallWidth);

    public override ulong GetType() => TwilightProjectiles.IceSnowballType.GetGameType();

    public override float GetGravity() => Fall;

    public override void Tick()
    {
        base.Tick();
        if (Level.IsClientSide)
            Trail(ParticleType.ParticleSnowballPoof, TrailSpread, 0.0, TrailCount);
    }

    public override bool Hurt(DamageSource source, float damage)
    {
        base.Hurt(source, damage);
        Burst();
        return true;
    }

    protected override void HitBlock(HitResult wall) => Burst();

    protected override void HitEntity(Entity target)
    {
        if (!Level.IsClientSide && target is LivingEntity)
            target.Hurt(ForestStrike.Snowball(this, GetOwner()), Damage);
        Burst();
    }

    protected override void ShowBurst() => Trail(ParticleType.ParticleSnowballPoof, 0.0, 0.0, Flakes);
}

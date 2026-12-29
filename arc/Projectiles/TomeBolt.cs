using ArcTwilightForest.Combat;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using GameItems = ConsolesForever.Items.Items;

namespace ArcTwilightForest.Projectiles;

public sealed class TomeBolt : ForestProjectile
{
    private const float Fall = 0.003f;
    private const double TrailSpread = 0.125;
    private const int TrailCount = 5;
    private const float Damage = 3.0f;
    private const int TicksPerSecond = 20;
    private const int EasySeconds = 2;
    private const int NormalSeconds = 6;
    private const int HardSeconds = 8;
    private const int Scraps = 8;
    private const double ScrapSpread = 0.05;
    private const double ScrapLift = 0.2;

    public TomeBolt(Level level) : base(level) =>
        SetSize(TwilightProjectiles.SmallWidth, TwilightProjectiles.SmallWidth);

    internal TomeBolt(Level level, LivingEntity owner) : base(level, owner) =>
        SetSize(TwilightProjectiles.SmallWidth, TwilightProjectiles.SmallWidth);

    public override ulong GetType() => TwilightProjectiles.TomeBoltType.GetGameType();

    public override float GetGravity() => Fall;

    public override void Tick()
    {
        base.Tick();
        if (Level.IsClientSide)
            Trail(ParticleType.ParticleCrit, TrailSpread, 0.0, TrailCount);
    }

    protected override void HitBlock(HitResult wall) => Burst();

    protected override void HitEntity(Entity target)
    {
        LivingEntity owner = GetOwner();
        DamageSource words = Random.NextBoolean()
            ? ForestStrike.LoseWords(this, owner)
            : ForestStrike.School(this, owner);
        if (!Level.IsClientSide && target is LivingEntity victim && victim.Hurt(words, Damage))
            victim.AddEffect(new MobEffectInstance(MobEffects.MovementSlowdown, GetSlowTicks(), 1), null);
        Burst();
    }

    protected override void ShowBurst()
    {
        int[] paper = { Item.GetId(GameItems.Paper) };
        for (int i = 0; i < Scraps; ++i)
            Level.AddParticle(ParticleType.ParticleIconCrack, X, Y, Z, Random.NextGaussian() * ScrapSpread,
                Random.NextDouble() * ScrapLift, Random.NextGaussian() * ScrapSpread, paper);
    }

    private int GetSlowTicks()
    {
        Difficulty difficulty = Level.GetDifficulty();
        int seconds = difficulty == Difficulty.Easy ? EasySeconds :
            difficulty == Difficulty.Normal ? NormalSeconds : HardSeconds;
        return seconds * TicksPerSecond;
    }
}

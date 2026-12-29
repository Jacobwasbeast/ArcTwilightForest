using System;
using ArcTwilightForest.Combat;
using ArcTwilightForest.Mobs.Goals;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals.Combat;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs.Monsters;

public sealed class FireBeetle : ForestArthropod, IBreather
{
    private const double Health = 25.0;
    private const double Pace = 0.23;
    private const double Bite = 4.0;
    private const float BreathRange = 5.0f;
    private const int BreathTicks = 30;
    private const float BreathChance = 0.1f;
    private const float BreathDamage = 2.0f;
    private const float BreathSound = 0.5f;
    private const int BurnSeconds = 10;
    private const int Flames = 2;
    private const double MouthReach = 0.9;
    private const double MouthHeight = 0.25;
    private const double Scatter = 0.0075;
    private const double Spread = 5.0;
    private const double SpreadRange = 2.5;
    private const double FlameSpeed = 0.15;
    private const int NeckReach = 500;

    private static EntityDataAccessor<bool> s_breathing;

    public FireBeetle(Level level) : base(level)
    {
    }

    bool IBreather.IsBreathing
    {
        get => IsBreathing;
        set => EntityData.Set(s_breathing, value, true);
    }

    internal override MobKind Kind => LairMonsters.FireBeetle;

    private bool IsBreathing => EntityData.Get(s_breathing);

    internal static void DefineData(ulong type) =>
        s_breathing = SynchedEntityData.DefineId(type, EntityType.Monster, EntityDataSerializers.Boolean);

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(0, new FloatGoal(this), true);
        GoalSelector.AddGoal(2, new BreathGoal<FireBeetle>(this, BreathRange, BreathTicks, BreathChance), true);
        GoalSelector.AddGoal(3, new MeleeAttackGoal(this, 1.0, false), true);
        GoalSelector.AddGoal(6, new WaterAvoidingRandomStrollGoal(this, 1.0), true);
        CommonGoals.AddHunting(this);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        SetStats(Health, Pace, Bite);
    }

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_breathing, false);
    }

    public override void AiStep()
    {
        base.AiStep();
        if (!IsBreathing)
            return;
        if (Level.IsClientSide)
            BlowFire();
        else
            PlaySound(LairMonsters.FireBeetleShoot, Random.NextFloat() * BreathSound,
                Random.NextFloat() * BreathSound);
    }

    public override int GetMaxHeadXRot() => NeckReach;

    public override bool DoHurtTarget(Entity target) =>
        IsBreathing ? target.Hurt(ForestStrike.Scorch(this), BreathDamage) : base.DoHurtTarget(target);

    void IBreather.BreatheOn(Entity target)
    {
        if (!target.FireImmune && target.Hurt(ForestStrike.Scorch(this), BreathDamage))
            target.SetSecondsOnFire(BurnSeconds);
    }

    private void BlowFire()
    {
        Vec3 look = GetLookAngle();
        double x = X + look.X * MouthReach;
        double y = Y + MouthHeight + look.Y * MouthReach;
        double z = Z + look.Z * MouthReach;
        for (int i = 0; i < Flames; ++i)
        {
            double spread = (Spread + Random.NextDouble() * SpreadRange) * Scatter;
            double speed = FlameSpeed + Random.NextDouble() * FlameSpeed;
            Level.AddParticle(ParticleType.ParticleFlame, x, y, z, (look.X + Random.NextGaussian() * spread) * speed,
                (look.Y + Random.NextGaussian() * spread) * speed, (look.Z + Random.NextGaussian() * spread) * speed,
                Array.Empty<int>());
        }
    }
}

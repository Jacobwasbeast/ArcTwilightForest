using System;
using ArcTwilightForest.Frost;
using ArcTwilightForest.Mobs.Goals;
using ArcTwilightForest.Terrain;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals.Combat;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Mobs.Monsters;

public sealed class WinterWolf : HostileWolf, IBreather
{
    private const double Health = 30.0;
    private const double Pace = 0.3;
    private const double Bite = 6.0;
    private const float BreathRange = 5.0f;
    private const int BreathTicks = 30;
    private const float BreathChance = 0.1f;
    private const float BreathDamage = 2.0f;
    private const float BreathSound = 0.5f;
    private const int Flakes = 10;
    private const double MouthReach = 0.5;
    private const double MouthHeight = 1.25;
    private const double Scatter = 0.0075;
    private const double FlakeSpeed = 3.0;
    private const double FlakeSpeedSpread = 0.15;
    private const double Spread = 5.0;
    private const double SpreadRange = 2.5;

    private static EntityDataAccessor<bool> s_breathing;

    public WinterWolf(Level level) : base(level)
    {
    }

    bool IBreather.IsBreathing
    {
        get => IsBreathing;
        set => EntityData.Set(s_breathing, value, true);
    }

    internal override MobKind Kind => TwilightMonsters.WinterWolf;

    private protected override SoundEvent TargetSound => TwilightMonsters.WinterWolfTarget;

    private bool IsBreathing => EntityData.Get(s_breathing);

    internal static void DefineData(ulong type) =>
        s_breathing = SynchedEntityData.DefineId(type, EntityType.Monster, EntityDataSerializers.Boolean);

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(0, new FloatGoal(this), true);
        GoalSelector.AddGoal(2, new BreathGoal<WinterWolf>(this, BreathRange, BreathTicks, BreathChance), true);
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
            BlowSnow();
        else
            PlaySound(TwilightMonsters.WinterWolfShoot, Random.NextFloat() * BreathSound,
                Random.NextFloat() * BreathSound);
    }

    public override bool IsDarkEnoughToSpawn() =>
        Level.GetBiome(new BlockPos(this)) is TwilightBiome { Kind: ForestBiome.SnowyForest } ||
        base.IsDarkEnoughToSpawn();

    void IBreather.BreatheOn(Entity target) => target.Hurt(DamageSource.CreateMobAttack(this), BreathDamage);

    private void BlowSnow()
    {
        Vec3 look = GetLookAngle();
        double x = X + look.X * MouthReach;
        double y = Y + MouthHeight + look.Y * MouthReach;
        double z = Z + look.Z * MouthReach;
        for (int i = 0; i < Flakes; ++i)
        {
            double spread = (Spread + Random.NextDouble() * SpreadRange) * Scatter;
            double speed = FlakeSpeed + Random.NextDouble() * FlakeSpeedSpread;
            Level.AddParticle(TwilightFrost.Snow, x, y, z, (look.X + Random.NextGaussian() * spread) * speed,
                (look.Y + Random.NextGaussian() * spread) * speed, (look.Z + Random.NextGaussian() * spread) * speed,
                Array.Empty<int>());
        }
    }
}

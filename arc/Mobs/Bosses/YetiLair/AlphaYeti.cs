using System;
using ArcTwilightForest.Combat;
using ArcTwilightForest.Geometry;
using ArcTwilightForest.Mobs.Goals;
using ArcTwilightForest.Mobs.Mounts;
using ArcTwilightForest.Projectiles;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs.Bosses.YetiLair;

public sealed class AlphaYeti : ForestBoss, IRangedAttackMob, IHostileMount
{
    private const int HomeRadius = 30;
    private const double Health = 200.0;
    private const double Pace = 0.38;
    private const double Attack = 1.0;
    private const double Sight = 40.0;
    private const double Weight = 0.5;
    private const int Reward = 317;
    private const float Volume = 4.0f;
    private const float HeadTurn = 100.0f;
    private const float RampageStride = 0.6f;
    private const int MostBumps = 15;
    private const double SlamReach = 5.0;
    private const float SlamDamage = 5.0f;
    private const double SlamLift = 0.4;
    private const float BombSpeed = 1.6f;
    private const double BombLift = 0.2;
    private const int WorstAim = 14;
    private const int AimPerDifficulty = 4;

    private static EntityDataAccessor<bool> s_rampaging;
    private static EntityDataAccessor<bool> s_tired;

    private int _bumps;

    public AlphaYeti(Level level) : base(level) => ExperienceReward = Reward;

    float IHostileMount.SeatHeight => BbHeight;

    float IHostileMount.SeatReach => 0.4f;

    internal override BossKind Boss => TwilightBosses.AlphaYeti;

    internal bool IsAngered { get; private set; }

    internal bool IsRampaging
    {
        get => EntityData.Get(s_rampaging);
        set => EntityData.Set(s_rampaging, value, true);
    }

    internal bool IsTired
    {
        get => EntityData.Get(s_tired);
        set
        {
            EntityData.Set(s_tired, value, true);
            IsAngered = false;
        }
    }

    internal static void DefineData(ulong type)
    {
        DefineHome(type);
        s_rampaging = SynchedEntityData.DefineId(type, EntityType.Monster, EntityDataSerializers.Boolean);
        s_tired = SynchedEntityData.DefineId(type, EntityType.Monster, EntityDataSerializers.Boolean);
    }

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_rampaging, false);
        EntityData.Define(s_tired, false);
    }

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(0, new FloatGoal(this), true);
        GoalSelector.AddGoal(1, new ExhaustionGoal(this), true);
        GoalSelector.AddGoal(3, new RampageGoal(this), true);
        GoalSelector.AddGoal(4, new IceThrowGoal(this), true);
        GoalSelector.AddGoal(4, new ThrowRiderGoal(this, 1.0, YetiLairSounds.Grip), true);
        GoalSelector.AddGoal(5, new WalkHomeGoal(this, HomePace), true);
        GoalSelector.AddGoal(5, new WaterAvoidingRandomStrollGoal(this, 2.0), true);
        CommonGoals.AddLooking(this, 6);
        CommonGoals.AddHunting(this);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        SetStats(Health, Pace, Attack);
        GetAttribute(SharedMonsterAttributes.FollowRange).SetBaseValue(Sight);
        GetAttribute(SharedMonsterAttributes.KnockbackResistance).SetBaseValue(Weight);
    }

    public override float GetVoicePitch() => 0.5f + Random.NextFloat() * 0.5f;

    public override float GetSoundVolume() => Volume;

    public override void SetTarget(LivingEntity target)
    {
        if (target != null && target != GetTarget())
            PlaySound(YetiLairSounds.Alert, Volume, GetVoicePitch());
        base.SetTarget(target);
    }

    public override void AiStep()
    {
        base.AiStep();
        if (HostileGrip.GetVictim(this) is { } victim)
            GetLookControl().SetLookAt(victim, HeadTurn, HeadTurn);
        if (!Level.IsClientSide)
            return;
        if (IsRampaging)
        {
            YetiWeather.ShowBlizzard(this);
            AnimationSpeed += RampageStride;
        }

        if (IsTired)
            YetiWeather.ShowSweat(this);
    }

    public override void CustomServerAiStep()
    {
        base.CustomServerAiStep();
        if (IsRampaging && (HorizontalCollision || VerticalCollision))
            ++_bumps;
        if (_bumps < MostBumps)
            return;
        Smash(BoundingBox);
        _bumps = 0;
    }

    public override bool Hurt(DamageSource source, float damage)
    {
        if ((!IsAngered && !IsTired && source.Projectile) || !base.Hurt(source, damage))
            return false;
        IsAngered = true;
        return true;
    }

    public override void CauseFallDamage(float fallDistance, float damageMultiplier)
    {
        if (!Level.IsClientSide && IsRampaging)
        {
            PlayIce();
            HurtNearby();
        }

        base.CauseFallDamage(fallDistance, damageMultiplier);
    }

    public override void PositionRider(Entity passenger) => HostileGrip.Seat(this, passenger);

    public void PerformRangedAttack(LivingEntity target, float distanceFactor)
    {
        if (IsAngered)
            return;
        var bomb = new IceBomb(Level, this);
        double x = target.X - X;
        double z = target.Z - Z;
        double y = target.BoundingBox.MinY + target.BbHeight / 3.0f - bomb.Y;
        bomb.Shoot(x, y + Math.Sqrt(x * x + z * z) * BombLift, z, BombSpeed,
            WorstAim - Level.GetDifficulty().Id * AimPerDifficulty);
        Throw(bomb);
    }

    internal void Throw(IceBomb bomb)
    {
        PlayIce();
        Level.AddEntity(bomb);
    }

    internal void Smash(AABB box)
    {
        if (!Griefing.IsAllowed(Level))
            return;
        foreach (BlockPos pos in BlockBox.Each(new BlockPos(box.MinX, box.MinY, box.MinZ),
                     new BlockPos(box.MaxX, box.MaxY, box.MaxZ)))
            if (Griefing.CanBreak(Level, pos, Level.GetBlockState(pos)))
                Level.DestroyBlock(pos, false);
    }

    private protected override HomeArea MakeHome() => new(HomeRadius);

    protected override Block PickChest() => TwilightRegistry.FindBlock("canopy_chest");

    private void PlayIce() =>
        PlaySound(YetiLairSounds.Ice, 1.0f, 1.0f / (Random.NextFloat() * 0.4f + 0.8f));

    private void HurtNearby()
    {
        foreach (Entity entity in Level.GetEntitiesOfClass(typeof(LivingEntity),
                     BoundingBox.Grow(SlamReach, 0.0, SlamReach)))
        {
            if (entity == this || !entity.Hurt(DamageSource.CreateMobAttack(this), SlamDamage))
                continue;
            entity.Push(0.0, SlamLift, 0.0);
            entity.HurtMarked = true;
        }
    }
}

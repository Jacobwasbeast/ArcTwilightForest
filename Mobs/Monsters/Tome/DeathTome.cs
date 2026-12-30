using ConsolesForever.Entities.Ai.Selectors;
using System;
using ArcTwilightForest.Mobs.Goals;
using ArcTwilightForest.Projectiles;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Crafting;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Control;
using ConsolesForever.Entities.Ai.Goals.Combat;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;
using GameEntityType = ConsolesForever.Entities.EntityType;

namespace ArcTwilightForest.Mobs.Monsters.Tome;

public sealed class DeathTome : ForestMonster, IRangedAttackMob
{
    private const string LecternTag = "on_lectern";
    private const double Health = 20.0;
    private const double Pace = 0.25;
    private const double FlightPace = 0.6;
    private const double Attack = 4.0;
    private const int MaxTurn = 10;
    private const int ShotInterval = 100;
    private const float ShotRange = 5.0f;
    private const double ShotDrop = 1.1;
    private const float ShotSpeed = 0.6f;
    private const float ShotSpread = 6.0f;
    private const double Drift = 0.6;
    private const double Leap = 0.25;
    private const double AmbushRange = 3.0;
    private const double AmbushTolerance = 0.25;
    private const float BurnFactor = 2.0f;

    private static EntityDataAccessor<bool> s_onLectern;

    public DeathTome(Level level) : base(level)
    {
        GetAttributes().RegisterAttribute(SharedMonsterAttributes.FlyingSpeed).SetBaseValue(FlightPace);
        MoveControl = new FlyingMoveControl(this, MaxTurn, false);
    }

    internal PageFlip Pages { get; } = new();

    internal bool IsOnLectern
    {
        get => EntityData.Get(s_onLectern);
        set => EntityData.Set(s_onLectern, value, true);
    }

    internal override MobKind Kind => TomeMonsters.DeathTome;

    internal static void DefineData(ulong type) =>
        s_onLectern = SynchedEntityData.DefineId(type, GameEntityType.Monster, EntityDataSerializers.Boolean);

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_onLectern, false);
    }

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(0, new FloatGoal(this), true);
        GoalSelector.AddGoal(4, new RangedAttackGoal(this, this, 1.0, ShotInterval, ShotRange), true);
        GoalSelector.AddGoal(5, new WaterAvoidingRandomFlyingGoal(this, 1.0), true);
        CommonGoals.AddLooking(this, 6);
        CommonGoals.AddHunting(this);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        SetStats(Health, Pace, Attack);
    }

    public override PathNavigation CreateNavigation(Level level) => new TomeNavigation(this, level);

    public override bool IsPersistenceRequired() => base.IsPersistenceRequired() || IsOnLectern;

    public override bool CanRide(Entity vehicle) => false;

    public override void CheckFallDamage(double y, bool onGround, Block block, BlockPos pos)
    {
    }

    public override SoundEvent GetAmbientSound() => IsOnLectern ? null : base.GetAmbientSound();

    public override void Tick()
    {
        if (Level.IsClientSide)
            Pages.Tick(Random, IsOnLectern);
        base.Tick();
    }

    public override void AiStep()
    {
        if (IsOnLectern)
        {
            BlockState lectern = Level.GetBlockState(new BlockPos(this));
            if (lectern.GetBlock() is LecternBlock)
            {
                LieInWait(lectern);
                return;
            }

            if (!Level.IsClientSide)
                IsOnLectern = false;
        }

        base.AiStep();
        if (!OnGround && Yd < 0.0)
            Yd *= Drift;
        if (Level.IsClientSide)
            Level.AddParticle(ParticleType.ParticleEnchantmentTable, X + (Random.NextDouble() - 0.5) * BbWidth,
                Y + Random.NextDouble() * (BbHeight - 0.75) + 0.5, Z + (Random.NextDouble() - 0.5) * BbWidth, 0.0, 0.5,
                0.0, Array.Empty<int>());
    }

    public override bool Hurt(DamageSource source, float damage)
    {
        if (source.Fire)
            damage *= BurnFactor;
        if (!base.Hurt(source, damage))
            return false;
        if (damage <= 0.0f || Level.IsClientSide)
            return true;
        if (IsOnLectern)
            LeaveLectern();
        MobDrops.Spill(this, TomeMonsters.TornPages, source, 1.0f);
        return true;
    }

    public void PerformRangedAttack(LivingEntity target, float distanceFactor)
    {
        var bolt = new TomeBolt(Level, this);
        bolt.LobAt(target, ShotDrop, ShotSpeed, ShotSpread);
        Level.AddEntity(bolt);
    }

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        tag.PutBoolean(LecternTag, IsOnLectern);
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        IsOnLectern = tag.GetBoolean(LecternTag);
    }

    private void LieInWait(BlockState lectern)
    {
        float facing = lectern.GetValue(LecternBlock.Facing()).ToYRot();
        YRot = YRotO = YBodyRot = YBodyRotO = YHeadRot = YHeadRotO = facing;
        if (Level.IsClientSide || FindVictim() is not { } victim)
            return;
        SetTarget(victim);
        LeaveLectern();
        PerformRangedAttack(victim, 1.0f);
    }

    private Player FindVictim()
    {
        Player player = Level.GetNearestPlayer(X, Y, Z, AmbushRange, true, -1.0);
        return player != null && !player.IsSneaking() && EntitySelector.NoCreativeOrSpectator.Apply(player) &&
               Gaze.IsOn(player, this, AmbushTolerance)
            ? player
            : null;
    }

    private void LeaveLectern()
    {
        IsOnLectern = false;
        Xd = 0.0;
        Yd = Leap;
        Zd = 0.0;
    }
}

using System;
using Arc.Api.Tags;
using Arc.Api.Util;
using ArcTwilightForest.Mobs.Goals;
using ArcTwilightForest.Mobs.Mounts;
using ArcTwilightForest.Projectiles;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Ai.Goals.Combat;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Ai.Goals.Targeting;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs.Monsters;

public sealed class Troll : ForestMonster, IRangedAttackMob
{
    private const string HasRockTag = "HasRock";
    private const string CooldownTag = "RockCooldown";
    private const string RockTag = "RockState";
    private const double Health = 30.0;
    private const double Pace = 0.25;
    private const double Punch = 7.0;
    private const double PunchPace = 1.2;
    private const double RockSight = 8.0;
    private const int QuickThrow = 20;
    private const int SlowThrow = 60;
    private const float ThrowRange = 15.0f;
    private const float ThrowSpeed = 1.6f;
    private const double ThrowArc = 0.2;
    private const int ShortestCooldown = 300;
    private const int CooldownSpread = 100;
    private const double GrabWidth = 2.0;
    private const double GrabHeight = 3.0;
    private const double CarryHeight = 1.25;
    private const int RipenRange = 12;
    private const int RipenSteps = 5;
    private const int GrowthEvent = 2004;

    private static readonly AttributeBoost s_rockSight = new(SharedMonsterAttributes.FollowRange,
        "rock_follow_boost", RockSight, AttributeBoost.Add);
    private static readonly Tag<Block> s_rocks = TagRegistry.Block(new Identifier("base_stone_overworld"));

    private static EntityDataAccessor<bool> s_hasRock;

    private Goal _throwGoal;
    private Goal _punchGoal;
    private BlockState _rock;
    private int _cooldown;

    public Troll(Level level) : base(level) => ResetCooldown();

    internal override MobKind Kind => LairMonsters.Troll;

    internal bool HasRock => EntityData.Get(s_hasRock);

    internal static void DefineData(ulong type) =>
        s_hasRock = SynchedEntityData.DefineId(type, EntityType.Monster, EntityDataSerializers.Boolean);

    public override void RegisterGoals()
    {
        _throwGoal = new RangedAttackGoal(this, this, 1.0, QuickThrow, SlowThrow, ThrowRange);
        _punchGoal = new MeleeAttackGoal(this, PunchPace, false);
        GoalSelector.AddGoal(1, new FloatGoal(this), true);
        GoalSelector.AddGoal(2, new RestrictSunGoal(this), true);
        GoalSelector.AddGoal(3, new FleeSunGoal(this, 1.0), true);
        GoalSelector.AddGoal(4, _punchGoal, false);
        CommonGoals.AddIdling(this, 5, 6);
        CommonGoals.AddRevenge(this, true);
        TargetSelector.AddGoal(2, new NearestAttackableTargetGoal(this, typeof(Player), true, false, false), true);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        SetStats(Health, Pace, Punch);
    }

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_hasRock, false);
    }

    public override void Tick()
    {
        base.Tick();
        if (Level.IsClientSide || HasRock || GetTarget() == null)
            return;
        if (_cooldown > 0)
            --_cooldown;
        else
            LookForRock();
    }

    public override double GetRideHeight() => BbHeight * CarryHeight;

    public override void PositionRider(Entity passenger)
    {
        base.PositionRider(passenger);
        passenger.YRot = YBodyRot;
        passenger.YRotO = YBodyRotO;
    }

    public void PerformRangedAttack(LivingEntity target, float distanceFactor)
    {
        if (!HasRock)
            return;
        var rock = new ThrownBlock(Level, this, _rock ?? Blocks.Stone.DefaultBlockState);
        double x = target.X - X;
        double z = target.Z - Z;
        double arc = Math.Sqrt(x * x + z * z) * ThrowArc;
        rock.Shoot(x, target.BoundingBox.MinY + target.BbHeight / 3.0f - rock.Y + arc, z, ThrowSpeed,
            4 - Level.GetDifficulty().Id);
        PlaySound(LairMonsters.TrollThrow, 1.0f, 1.0f / (Random.NextFloat() * 0.4f + 0.8f));
        Level.AddEntity(rock);
        DropRock();
    }

    public override void TickDeath()
    {
        base.TickDeath();
        if (!Level.IsClientSide && DeathTime % RipenSteps == 0)
            RipenBerries(DeathTime / RipenSteps);
    }

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        tag.PutBoolean(HasRockTag, HasRock);
        tag.PutInt(CooldownTag, _cooldown);
        if (_rock == null)
            return;
        tag.Put(RockTag, NbtUtils.WriteBlockState(_rock));
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        _cooldown = tag.GetInt(CooldownTag);
        _rock = tag.Contains(RockTag) ? NbtUtils.ReadBlockState(tag.GetCompound(RockTag)) : null;
        SetHasRock(tag.GetBoolean(HasRockTag));
    }

    private void LookForRock()
    {
        var pos = new BlockPos(X - GrabWidth + Random.NextDouble() * GrabWidth * 2.0,
            Y + Random.NextDouble() * GrabHeight, Z - GrabWidth + Random.NextDouble() * GrabWidth * 2.0);
        BlockState state = Level.GetBlockState(pos);
        if (!s_rocks.Contains(state.GetBlock()) || !CanReach(pos))
            return;
        _rock = state;
        Level.RemoveBlock(pos);
        SetHasRock(true);
        PlaySound(LairMonsters.TrollGrab, 1.0f, 1.0f);
        var rock = new ThrownBlock(Level, this, state);
        rock.StartRiding(this, true);
        Level.AddEntity(rock);
    }

    private bool CanReach(BlockPos pos)
    {
        HitResult hit = Level.Clip(Vec3.NewTemp(Mth.Floor(X) + 0.5, pos.Y + 0.5, Mth.Floor(Z) + 0.5),
            Vec3.NewTemp(pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5));
        return hit == null || hit.AsBlockPos == pos;
    }

    private void DropRock()
    {
        SetHasRock(false);
        _rock = null;
        ResetCooldown();
        if (HostileGrip.GetVictim(this) is ThrownBlock rock)
            rock.Remove();
    }

    private void SetHasRock(bool hasRock)
    {
        EntityData.Set(s_hasRock, hasRock, true);
        s_rockSight.Set(this, hasRock);
        GoalSelector.RemoveGoal(_punchGoal);
        GoalSelector.RemoveGoal(_throwGoal);
        GoalSelector.AddGoal(4, hasRock ? _throwGoal : _punchGoal, false);
    }

    private void ResetCooldown() => _cooldown = ShortestCooldown + Random.NextInt(CooldownSpread);

    private void RipenBerries(int step)
    {
        var center = new BlockPos(this);
        for (int x = -RipenRange; x <= RipenRange; ++x)
        for (int y = -RipenRange; y <= RipenRange; ++y)
        for (int z = -RipenRange; z <= RipenRange; ++z)
        {
            BlockPos pos = center.Offset(x, y, z);
            if (Math.Abs(pos.X + pos.Y + pos.Z) % RipenSteps != step ||
                Level.GetBlockState(pos).GetBlock() != LairMonsters.UnripeBerry || !Random.NextBoolean())
                continue;
            Level.SetBlockAndUpdate(pos, LairMonsters.Berry.DefaultBlockState);
            Level.LevelEvent(GrowthEvent, pos, 0);
        }
    }
}

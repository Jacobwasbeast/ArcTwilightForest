using System;
using ArcTwilightForest.Combat;
using ArcTwilightForest.Geometry;
using ArcTwilightForest.Mobs.Goals;
using ArcTwilightForest.Sounds;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals.Combat;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs.Monsters.Goblins;

public sealed class BlockChainGoblin : ForestMonster
{
    private const double Health = 20.0;
    private const double Pace = 0.28;
    private const double Attack = 8.0;
    private const double Shell = 11.0;
    private const double DangerRange = 2.0;
    private const double DangerPace = 2.0;
    private const int Recoil = 40;
    private const float TurnSpeed = 16.0f;
    private const int FullTurn = 360;
    private const float LooseChain = 0.3f;
    private const float TautChain = 0.9f;
    private const double ChainTop = 1.5;
    private const double ChainSag = 4.0;
    private const float LongestThrow = 6.0f;
    private const float ThrowSpeed = 0.5f;
    private const float PullSpeed = 1.5f;
    private const double Lift = 0.4;
    private const double Shove = 0.05;
    private const float CollideVolume = 0.65f;
    private const float CollidePitch = 0.75f;

    private static EntityDataAccessor<bool> s_swinging;
    private static EntityDataAccessor<bool> s_throwing;

    private readonly SwungBlock _block = new();
    private int _recoil;

    public BlockChainGoblin(Level level) : base(level)
    {
    }

    internal override MobKind Kind => LairMonsters.BlockChainGoblin;

    internal SwungBlock SpikedBlock => _block;

    internal float ThrowLength { get; private set; }

    internal bool IsThrowing
    {
        get => EntityData.Get(s_throwing);
        set => EntityData.Set(s_throwing, value, true);
    }

    private bool IsSwinging => EntityData.Get(s_swinging);

    internal static void DefineData(ulong type)
    {
        s_swinging = SynchedEntityData.DefineId(type, EntityType.Monster, EntityDataSerializers.Boolean);
        s_throwing = SynchedEntityData.DefineId(type, EntityType.Monster, EntityDataSerializers.Boolean);
    }

    internal float GetChainAngle(float partialTick) =>
        ((Level.GetGameTime() * (long)TurnSpeed + Id) % FullTurn) + TurnSpeed * partialTick;

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(0, new FloatGoal(this), true);
        GoalSelector.AddGoal(1, new AvoidDangerGoal(this, typeof(PrimedTnt), DangerRange, 1.0, DangerPace), true);
        GoalSelector.AddGoal(4, new ThrowBlockGoal(this), true);
        GoalSelector.AddGoal(5, new MeleeAttackGoal(this, 1.0, false), true);
        CommonGoals.AddIdling(this, 6, 7);
        CommonGoals.AddHunting(this);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        SetStats(Health, Pace, Attack);
        GetAttribute(SharedMonsterAttributes.Armor).SetBaseValue(Shell);
    }

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_swinging, false);
        EntityData.Define(s_throwing, false);
    }

    public override bool DoHurtTarget(Entity target) =>
        MobStrike.Hit(this, target, ForestStrike.Spike(this, this), null);

    public override void Tick()
    {
        base.Tick();
        if (!IsAlive())
        {
            DropBlock();
            return;
        }

        if (_recoil > 0)
            --_recoil;
        if (!Level.IsClientSide)
            EntityData.Set(s_swinging, Swinging || (GetTarget() != null && _recoil == 0), false);
        if (ThrowLength >= LongestThrow && !Level.IsClientSide)
            IsThrowing = false;
        _block.Move(ThrowLength > 0.0f ? GetThrownPosition() : GetSwungPosition());
        if (!Level.IsClientSide && (IsThrowing || IsSwinging))
            Strike();
        ThrowLength = IsThrowing
            ? Math.Min(ThrowLength + ThrowSpeed, LongestThrow)
            : Math.Max(ThrowLength - PullSpeed, 0.0f);
    }

    private void DropBlock()
    {
        bool wasGrounded = _block.IsGrounded;
        _block.Drop(Level);
        if (!Level.IsClientSide && !wasGrounded && _block.IsGrounded)
            PlaySound(TwilightSounds.ChainCollide, CollideVolume, CollidePitch);
    }

    private Vector3d GetThrownPosition()
    {
        Vec3 look = GetViewVector(1.0f);
        return new Vector3d(X + look.X * ThrowLength, Y + GetEyeHeight(), Z + look.Z * ThrowLength);
    }

    private Vector3d GetSwungPosition()
    {
        float length = IsSwinging ? TautChain : LooseChain;
        float angle = GetChainAngle(0.0f) * Mth.DegToRad;
        return new Vector3d(X + Mth.Cos(angle) * length, Y + ChainTop - length / ChainSag,
            Z + Mth.Sin(angle) * length);
    }

    private void Strike()
    {
        foreach (Entity victim in Level.GetEntities(this, _block.GetStrikeBox(), null))
        {
            if (victim.IsPushable(this))
                Strike(victim);
        }

        if (!IsThrowing || !_block.IsInWall(Level))
            return;
        IsThrowing = false;
        PlaySound(TwilightSounds.ChainCollide, CollideVolume, CollidePitch);
    }

    private void Strike(Entity victim)
    {
        double side = Math.Sign(victim.X - _block.Position.X) * Shove;
        victim.Push(side, 0.0, Math.Sign(victim.Z - _block.Position.Z) * Shove);
        if (victim is not LivingEntity || !base.DoHurtTarget(victim))
            return;
        victim.Push(0.0, Lift, 0.0);
        PlaySound(TwilightSounds.ChainHit, 1.0f, 1.0f);
        _recoil = Recoil;
        IsThrowing = false;
    }
}

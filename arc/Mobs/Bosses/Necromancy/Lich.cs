using System;
using ArcTwilightForest.Combat;
using ArcTwilightForest.Mobs.Goals;
using ArcTwilightForest.Projectiles;
using ArcTwilightForest.Scepters;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Mobs.Bosses;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;
using GameItems = ConsolesForever.Items.Items;

namespace ArcTwilightForest.Mobs.Bosses.Necromancy;

public sealed class Lich : ForestBoss, IShotDeflector
{
    internal const int MostShields = 6;
    private const int HomeReach = 30;
    private const int DeepestMelee = 3;
    private const int DeepestIdle = 2;
    private const double Health = 100.0;
    private const double Pace = 0.45;
    private const double Attack = 3.0;
    private const double Sight = 35.0;
    private const double LeapRange = 20.0;
    private const float EyeLevel = 1.95f;
    private const int Reward = 217;
    private const int VanishTicks = 20;
    private const int CandleTicks = 40;
    private const int PopReady = 30;
    private const int ScepterTicks = 20;
    private const float WeakestShieldHit = 2.0f;
    private const double HandReach = 0.65;
    private const float ShotSpeed = 0.5f;

    private static EntityDataAccessor<bool> s_isShadow;
    private static EntityDataAccessor<bool> s_isBombNext;
    private static EntityDataAccessor<int> s_shields;
    private static EntityDataAccessor<int> s_vanished;
    private static EntityDataAccessor<int> s_phase;

    private Lich _master;
    private int _candleTicks;
    private int _hitsTaken;
    private LichPhase _shownPhase;

    public Lich(Level level) : base(level)
    {
        Leap = new LichLeap(this);
        Shadows = new LichShadows(this);
        Servants = new LichServants(this);
        ExperienceReward = Reward;
    }

    internal override BossKind Boss => TwilightBosses.Lich;

    internal LichLeap Leap { get; }

    internal LichShadows Shadows { get; }

    internal LichServants Servants { get; }

    internal int AttackRest { get; set; }

    internal int PopRest { get; set; }

    internal int ScepterRest { get; private set; }

    internal bool IsShadow => EntityData.Get(s_isShadow);

    internal bool IsVanished => EntityData.Get(s_vanished) > 0;

    internal bool IsBombNext
    {
        get => EntityData.Get(s_isBombNext);
        set => EntityData.Set(s_isBombNext, value, true);
    }

    internal int Shields
    {
        get => IsShadow ? 0 : EntityData.Get(s_shields);
        private set => EntityData.Set(s_shields, value, true);
    }

    internal LichPhase Phase
    {
        get
        {
            if (IsShadow || Shields > 0)
                return LichPhase.Shadows;
            if (Level.IsClientSide || Servants == null)
                return (LichPhase)EntityData.Get(s_phase);
            return Servants.IsSpent ? LichPhase.Melee : LichPhase.Minions;
        }
    }

    protected override bool HasBar => !IsShadow;

    protected override bool LeavesSpoils => !IsShadow && base.LeavesSpoils;

    protected override bool LeavesSpawner => !IsShadow;

    protected override bool IsDeathOver => DeathTime >= (IsShadow ? 1 : LichDeath.Ticks);

    private protected override BossBarColor BarTint
    {
        get
        {
            return Phase switch
            {
                LichPhase.Shadows => TwilightLich.ShieldedTint,
                LichPhase.Minions => TwilightLich.MinionsTint,
                _ => base.BarTint
            };
        }
    }

    protected override BossBarOverlay BarOverlay => Shields > 0 ? BossBarOverlay.Notched6 : base.BarOverlay;

    internal static void DefineData(ulong type)
    {
        DefineHome(type);
        s_isShadow = SynchedEntityData.DefineId(type, EntityType.Monster, EntityDataSerializers.Boolean);
        s_isBombNext = SynchedEntityData.DefineId(type, EntityType.Monster, EntityDataSerializers.Boolean);
        s_shields = SynchedEntityData.DefineId(type, EntityType.Monster, EntityDataSerializers.Int);
        s_vanished = SynchedEntityData.DefineId(type, EntityType.Monster, EntityDataSerializers.Int);
        s_phase = SynchedEntityData.DefineId(type, EntityType.Monster, EntityDataSerializers.Int);
    }

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_isShadow, false);
        EntityData.Define(s_isBombNext, false);
        EntityData.Define(s_shields, MostShields);
        EntityData.Define(s_vanished, 0);
        EntityData.Define(s_phase, (int)LichPhase.Shadows);
    }

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(0, new FloatGoal(this), true);
        GoalSelector.AddGoal(1, new BoredLookGoal(this), true);
        GoalSelector.AddGoal(1, new WatchTargetGoal(this), true);
        GoalSelector.AddGoal(1, new LichPopGoal(this), true);
        GoalSelector.AddGoal(1, new LichAbsorbGoal(this), true);
        GoalSelector.AddGoal(2, new LichShadowsGoal(this), true);
        GoalSelector.AddGoal(3, new LichMinionsGoal(this), true);
        GoalSelector.AddGoal(4, new LichMeleeGoal(this), true);
        CommonGoals.AddHunting(this, false);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        SetStats(Health, Pace, Attack);
        GetAttribute(SharedMonsterAttributes.FollowRange).SetBaseValue(Sight);
    }

    public override MobGroupData FinalizeMobSpawn(DifficultyInstance difficulty, MobGroupData data, string name)
    {
        data = base.FinalizeMobSpawn(difficulty, data, name);
        Hold(TwilightScepters.FortificationScepter);
        PlaySound(TwilightSounds.ShieldRaise, 1.5f, GetVoicePitch());
        Swing(InteractionHand.MainHand);
        return data;
    }

    public override float GetEyeHeight() => EyeLevel;

    public override MobType GetMobType() => MobType.Undead;

    public override bool IsInvisible() => IsVanished || (IsShadow && TickCount <= 10) || base.IsInvisible();

    public override ItemInstance GetMainHandItem() =>
        IsVanished && Level.IsClientSide ? ItemInstance.Empty : base.GetMainHandItem();

    public override bool DisplayFireAnimation() => DeathTime <= 0 && base.DisplayFireAnimation();

    public override SoundEvent GetAmbientSound() => IsShadow ? null : base.GetAmbientSound();

    public override SoundEvent GetDeathSound() =>
        DeathTime > 1 || IsShadow ? base.GetDeathSound() : Boss.Mob.Voice.Hurt;

    public override void AiStep()
    {
        base.AiStep();
        if (!IsAlive())
            return;
        if (IsVanished)
            Reappear();
        else if (Level.IsClientSide)
            LichAura.Draw(this);
    }

    public override void CustomServerAiStep()
    {
        if (IsShadow && !HasMaster())
        {
            Remove();
            return;
        }

        base.CustomServerAiStep();
        ShowPhase();
        if (IsAstray(X, Y, Z) && !IsVanished)
            Leap.Home();
        if (AttackRest > 0 && _candleTicks <= 0)
            --AttackRest;
        if (PopRest > 0 && GetHealth() < GetMaxHealth() && ScepterRest <= 0)
            --PopRest;
        if (ScepterRest > 0)
            --ScepterRest;
        else if (PopRest < PopReady && GetMainHandItem().GetItem() == TwilightScepters.LifeScepter)
            Hold(Phase == LichPhase.Minions ? TwilightScepters.ZombieScepter : GameItems.GoldenSword);
        if (_candleTicks <= 0 || GetTarget() == null)
            return;
        --_candleTicks;
        LichCandles.Corrupt(Level, Hearth, CandleTicks - _candleTicks, CandleTicks, _candleTicks == 0);
    }

    public override bool Hurt(DamageSource source, float damage)
    {
        if (Level.IsClientSide || source.BypassInvulFlag)
            return base.Hurt(source, damage);
        if (IsVanished || !IsAlive())
            return false;
        if (source == DamageSource.InWall && GetTarget() != null)
            Leap.ToNewTarget(LeapRange);
        if (IsShadow)
        {
            PlaySound(TwilightLich.ShadowHurt, 1.0f, GetVoicePitch() * 2.0f);
            return false;
        }

        if (source.GetEntity() is Lich)
            return false;
        if (Shields > 0)
        {
            HitShield(source, damage);
            return false;
        }

        if (!base.Hurt(source, damage))
            return false;
        if (!IsAlive() || Random.NextInt(Phase == LichPhase.Melee ? 6 : 3) > _hitsTaken++)
            return true;
        _hitsTaken = 0;
        Leap.ToNewTarget(LeapRange);
        return true;
    }

    public override void Die(DamageSource source)
    {
        base.Die(source);
        if (Level.IsClientSide || IsShadow)
            return;
        Shadows.Dismiss();
        if (Shields == 0)
            return;
        Shields = 0;
        PlaySound(TwilightSounds.ShieldBreak, 1.2f, GetVoicePitch() * 2.0f);
    }

    public override void DropAllDeathLoot(bool hitByPlayer, int lootingLevel, DamageSource source)
    {
        if (!IsShadow)
            base.DropAllDeathLoot(hitByPlayer, lootingLevel, source);
    }

    public override void TickDeath()
    {
        base.TickDeath();
        if (DeathTime >= LichDeath.CrownFall)
            SetItemInHand(InteractionHand.MainHand, ItemInstance.Empty);
        else if (FindWitness() is { } witness)
        {
            float yaw = (float)(Math.Atan2(witness.Z - Z, witness.X - X) * Mth.RadToDeg) - 90.0f;
            YHeadRot += Math.Clamp(Mth.WrapDegrees(yaw - YHeadRot), -30.0f, 30.0f);
            XRot = 0.0f;
        }
    }

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        tag.PutBoolean("IsShadow", IsShadow);
        tag.PutInt("ShieldStrength", Shields);
        tag.PutInt("HitsWithoutTeleport", _hitsTaken);
        Servants.Save(tag);
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        EntityData.Set(s_isShadow, tag.GetBoolean("IsShadow"), true);
        if (tag.Contains("ShieldStrength"))
            Shields = tag.GetInt("ShieldStrength");
        _hitsTaken = tag.GetInt("HitsWithoutTeleport");
        Servants.Load(tag);
    }

    bool IShotDeflector.Deflects(ForestProjectile shot)
    {
        if (Phase == LichPhase.Shadows || shot is not (ReturnableBolt or LichBomb) ||
            shot.GetOwner() is not (null or Player or Lich))
            return false;
        shot.Xd = (Xd + 0.5 - Random.NextDouble()) * 0.75;
        shot.Yd = (Yd + 0.75) * 1.5;
        shot.Zd = (Zd + 0.5 - Random.NextDouble()) * 0.75;
        shot.HurtMarked = true;
        shot.Owner = this;
        PlaySound(TwilightSounds.ShieldBlock, 0.5f, GetVoicePitch() * 1.5f);
        Swing(InteractionHand.MainHand);
        return true;
    }

    internal void Hold(Item item) => SetItemInHand(InteractionHand.MainHand, new ItemInstance(item));

    internal void Follow(Lich master)
    {
        _master = master;
        EntityData.Set(s_isShadow, true, true);
        if (master.Home.IsIn(Level))
            Settle(master.Home.Center.Value);
    }

    internal void DimCandles() => _candleTicks = CandleTicks;

    internal void VanishBriefly()
    {
        EntityData.Set(s_vanished, VanishTicks, true);
        SetJumping(false);
        ClearFire();
    }

    internal void VanishAlong(Lich master) => EntityData.Set(s_vanished, master.EntityData.Get(s_vanished), true);

    internal void RaiseLifeScepter()
    {
        ScepterRest = ScepterTicks + Random.NextInt(ScepterTicks);
        Hold(TwilightScepters.LifeScepter);
    }

    internal void LowerLifeScepter() => ScepterRest = 0;

    internal bool IsAstray(double x, double y, double z)
    {
        if (!Home.IsIn(Level))
            return false;
        int hearth = Home.Center.Value.Y;
        return !Home.Contains(Level, x, y, z) || (GetTarget() == null && Y < hearth - DeepestIdle) ||
               (Phase == LichPhase.Melee && Y < hearth - DeepestMelee);
    }

    internal void Shoot()
    {
        if (GetTarget() is not { } target)
            return;
        bool isBomb = IsBombNext;
        ForestProjectile shot = isBomb ? new LichBomb(Level, this) : new LichBolt(Level, this);
        float yaw = YBodyRot * Mth.DegToRad;
        double x = X + Mth.Cos(yaw) * HandReach;
        double z = Z + Mth.Sin(yaw) * HandReach;
        float pitch = (Random.NextFloat() - Random.NextFloat()) * 0.2f + 1.0f;
        PlaySound(TwilightLich.Shoot, GetSoundVolume(), isBomb ? pitch * 0.85f : pitch);
        shot.MoveTo(x, Y + BbHeight * 0.82, z, YRot, XRot);
        shot.Shoot(target.X - x, target.BoundingBox.MinY + target.BbHeight / 2.0f - (Y + BbHeight / 2.0f), target.Z - z,
            ShotSpeed, 1.0f);
        Level.AddEntity(shot);
        Swing(InteractionHand.MainHand);
    }

    internal void Devour(Mob prey, float healing)
    {
        prey.Remove();
        LifeHarvest.Shatter(prey);
        PlaySound(TwilightLich.PopMob, 3.0f, 0.4f + Random.NextFloat() * 0.2f);
        MagicTrail.Send(this, prey, this, MagicDust.Pack(1.0f, 0.5f, 0.5f));
        Heal(healing);
        Swing(InteractionHand.MainHand);
        PopRest = 40;
    }

    private protected override HomeArea MakeHome() => new(HomeReach);

    protected override Block PickChest() =>
        TwilightRegistry.FindBlock(Random.NextBoolean() ? "canopy_chest" : "twilight_oak_chest");

    protected override void ShowDeath()
    {
        if (!IsShadow)
            LichDeath.Draw(this);
    }

    protected override void Leave()
    {
        if (!IsShadow)
            LichCandles.Relight(Level, Hearth);
    }

    protected override float GetBarShare() =>
        Shields > 0 ? (float)Shields / MostShields : base.GetBarShare();

    private BlockPos Hearth => Home.IsIn(Level) ? Home.Center.Value : new BlockPos(this);

    private bool HasMaster()
    {
        _master ??= LichShadows.FindMaster(this);
        return _master != null && _master.IsAlive() && _master.Phase == LichPhase.Shadows;
    }

    private void ShowPhase()
    {
        LichPhase phase = Phase;
        if (phase == _shownPhase)
            return;
        _shownPhase = phase;
        EntityData.Set(s_phase, (int)phase, true);
        RefreshBarStyle();
    }

    private void Reappear()
    {
        if (Level.IsClientSide)
            return;
        if (GetTarget() is { } target)
            GetLookControl().SetLookAt(target, GetMaxHeadYRot(), GetMaxHeadXRot());
        int left = EntityData.Get(s_vanished) - 1;
        EntityData.Set(s_vanished, left, true);
        if (left <= 0)
            Leap.ShowArrival();
    }

    private void HitShield(DamageSource source, float damage)
    {
        if (!BreaksShields(source) || damage <= WeakestShieldHit)
        {
            PlaySound(TwilightSounds.ShieldBlock, 0.75f, GetVoicePitch() * 1.75f);
            if (source.GetEntity() is LivingEntity attacker)
                SetLastHurtByMob(attacker);
            return;
        }

        int left = --Shields;
        ShieldShards.Scatter(source, this);
        PlaySound(TwilightSounds.ShieldBreak, 1.5f + 0.25f * (MostShields - left) + (left == 0 ? 0.5f : 0.0f),
            GetVoicePitch() * 1.25f);
    }

    private LivingEntity FindWitness() =>
        GetTarget() ?? LastHurtByPlayer ?? Level.GetNearestPlayer(X, Y, Z, LeapRange, false, double.MaxValue);

    private static bool BreaksShields(DamageSource source) =>
        source.GetDirectEntity() is ReturnableBolt || (source.IsMagic && source is not ForestStrike);
}

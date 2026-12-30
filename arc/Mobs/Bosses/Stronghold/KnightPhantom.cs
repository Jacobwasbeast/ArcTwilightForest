using System;
using System.Collections.Generic;
using ArcTwilightForest.Combat;
using ArcTwilightForest.Feats;
using ArcTwilightForest.Mobs.Goals.Flight;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals.Targeting;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs.Bosses.Stronghold;

public sealed class KnightPhantom : ForestBoss
{
    internal const float Width = 1.25f;
    internal const float Height = 2.5f;
    private const double WitnessReach = 32.0;
    private const float ChargingWidth = 1.75f;
    private const float ChargingHeight = 4.0f;
    private const string CountTag = "TotalKnownKnights";
    private const string NumberTag = "MyNumber";
    private const string FormationTag = "Formation";
    private const string ProgressTag = "TicksProgress";
    private const string OverTag = "IsItOver";
    private const byte FadeAgainEvent = 61;
    private const int HomeRadius = 30;
    private const double Sight = 64.0;
    private const double Health = 35.0;
    private const double Pace = 0.7;
    private const double Strength = 1.0;
    private const int Reward = 93;
    private const double Ascent = 0.015;
    private const double Recoil = 0.2;
    private const double HighestRecoil = 0.4;
    private const int Wisps = 4;
    private const int ThoughtInterval = 2;

    private static readonly AttributeBoost s_charge = new(SharedMonsterAttributes.AttackDamage,
        "charging_attack_boost", 7.0, AttributeBoost.Add);

    private static readonly AttributeBoost s_guard = new(SharedMonsterAttributes.Armor, "inactive_armor_boost", 4.0,
        AttributeBoost.MultiplyTotal);

    private static readonly ResourceLocation s_defeatLoot =
        TwilightRegistry.Id("entities/knight_phantom_defeated");

    private static EntityDataAccessor<bool> s_isCharging;
    private static EntityDataAccessor<bool> s_isOver;

    private readonly KnightGuard _guard;
    private readonly KnightFading _fading;
    private int _known = int.MinValue;

    public KnightPhantom(Level level) : base(level)
    {
        Drill = new KnightDrill(this);
        _guard = new KnightGuard(this);
        _fading = new KnightFading(this);
        MoveControl = new DriftMoveControl(this);
        ExperienceReward = Reward;
        NoPhysics = true;
    }

    internal override BossKind Boss => TwilightBosses.KnightPhantom;

    internal KnightDrill Drill { get; }

    internal int Number { get; private set; }

    internal bool IsShown => _fading.IsShown;

    internal bool IsOver => EntityData.Get(s_isOver);

    internal bool IsCharging
    {
        get => EntityData.Get(s_isCharging);
        set
        {
            EntityData.Set(s_isCharging, value, true);
            s_charge.Set(this, value);
            s_guard.Set(this, !value);
            FitSize();
        }
    }

    protected override bool HasBar => Number == 0 && IsAlive();

    protected override bool LeavesSpoils => IsOver && base.LeavesSpoils;

    protected override bool IsDeathOver =>
        DeathTime >= KnightFading.FloatTicks + KnightFading.TrailTicks && FindComrades().Count == 0;

    internal static void DefineData(ulong type)
    {
        DefineHome(type);
        s_isCharging = SynchedEntityData.DefineId(type, EntityType.Monster, EntityDataSerializers.Boolean);
        s_isOver = SynchedEntityData.DefineId(type, EntityType.Monster, EntityDataSerializers.Boolean);
    }

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_isCharging, false);
        EntityData.Define(s_isOver, false);
    }

    public override void OnSyncedDataUpdated(EntityDataAccessorBase accessor)
    {
        base.OnSyncedDataUpdated(accessor);
        if (Level.IsClientSide && accessor.Id == s_isCharging.Id)
            FitSize();
    }

    public override void RegisterGoals()
    {
        TargetSelector.AddGoal(0, new NearestAttackableTargetGoal(this, typeof(Player), false, false, false), true);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        SetStats(Health, Pace, Strength);
    }

    public override MobGroupData FinalizeMobSpawn(DifficultyInstance difficulty, MobGroupData data, string spawner)
    {
        data = base.FinalizeMobSpawn(difficulty, data, spawner);
        KnightArms.Dress(this);
        PopulateDefaultEquipmentEnchantments(difficulty);
        s_guard.Set(this, true);
        return data;
    }

    public override MobType GetMobType() => MobType.Undead;

    public override bool IsInvulnerableTo(DamageSource source) =>
        source == DamageSource.InWall || base.IsInvulnerableTo(source);

    public override void AiStep()
    {
        base.AiStep();
        if (!Level.IsClientSide || !IsCharging || !IsAlive())
            return;
        for (int i = 0; i < Wisps; ++i)
        {
            ShedShard();
            Level.AddParticle(ParticleType.ParticleSmoke, X + (Random.NextFloat() - 0.5) * BbWidth,
                Y + Random.NextFloat() * (BbHeight - 0.75) + 0.5, Z + (Random.NextFloat() - 0.5) * BbWidth, 0.0, -0.1,
                0.0, Array.Empty<int>());
        }
    }

    public override void CustomServerAiStep()
    {
        if (_known == int.MinValue)
            UpdateNumber();
        base.CustomServerAiStep();
        if (TickCount % ThoughtInterval != 0)
            return;
        _guard.Tick();
        Drill.Tick();
    }

    public override void Travel(float xxa, float yya, float zza)
    {
        if (IsAlive())
            FreeFlight.Travel(this, xxa, yya, zza);
        else if (DeathTime <= KnightFading.FloatTicks)
            Move(MoverType.Self, 0.0, Ascent, 0.0, false);
    }

    public override void CheckFallDamage(double yd, bool onGround, Block block, BlockPos pos)
    {
    }

    public override bool DoHurtTarget(Entity target) =>
        MobStrike.Hit(this, target, ForestStrike.Haunt(this), null);

    public override bool Hurt(DamageSource source, float damage)
    {
        if (!IsDamageSourceBlocked(source))
            return base.Hurt(source, damage);
        PlaySound(SoundEvents.ShieldBlock, 1.0f, 0.8f + Random.NextFloat() * 0.4f);
        return false;
    }

    public override void Knockback(Entity attacker, float strength, double x, double z)
    {
        double length = Math.Sqrt(x * x + z * z);
        if (length <= 0.0)
            return;
        Xd = Xd / 2.0 - x / length * Recoil;
        Yd = Math.Min(Yd / 2.0 + Recoil, HighestRecoil);
        Zd = Zd / 2.0 - z / length * Recoil;
        HurtMarked = true;
    }

    public override void Die(DamageSource source)
    {
        base.Die(source);
        if (!Level.IsClientSide && FindComrades().Count > 0)
            HideBar();
    }

    public override void TickDeath()
    {
        base.TickDeath();
        if (DeathTime >= KnightFading.FloatTicks && BbWidth > 0.0f)
            SetSize(0.0f, 0.0f);
    }

    public override void HandleEntityEvent(byte @event, int data)
    {
        if (@event == FadeAgainEvent)
            DeathTime = 1;
        else
            base.HandleEntityEvent(@event, data);
    }

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        tag.PutInt(CountTag, _known);
        tag.PutInt(NumberTag, Number);
        tag.PutInt(FormationTag, (int)Drill.Formation);
        tag.PutInt(ProgressTag, Drill.Progress);
        tag.PutBoolean(OverTag, IsOver);
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        if (tag.Contains(CountTag))
            _known = tag.GetInt(CountTag);
        Number = tag.GetInt(NumberTag);
        Drill.Load(tag.GetInt(FormationTag), tag.GetInt(ProgressTag));
        EntityData.Set(s_isOver, tag.GetBoolean(OverTag), true);
        s_guard.Set(this, true);
    }

    internal void Enlist(int number)
    {
        Number = number;
        KnightArms.Hold(this, number % KnightArms.Kinds);
        if (number == 0 && IsAlive())
            ShowBar(Sight);
    }

    internal void UpdateNumber()
    {
        List<KnightPhantom> knights = FindComrades();
        var taken = new HashSet<int>();
        foreach (KnightPhantom knight in knights)
        {
            if (knight == this)
                continue;
            taken.Add(knight.Number);
            if (knight.Number == 0 && knight.Home.IsIn(Level))
                Settle(knight.Home.Center.Value);
        }

        _known = Math.Max(_known, knights.Count);
        int free = 0;
        while (taken.Contains(free))
            ++free;
        if (Number > free || taken.Contains(Number))
            Enlist(free);
    }

    internal List<KnightPhantom> FindComrades()
    {
        List<KnightPhantom> knights = FindKnights();
        knights.RemoveAll(knight => !knight.IsAlive());
        return knights;
    }

    internal List<KnightPhantom> FindKnights()
    {
        var knights = new List<KnightPhantom>();
        foreach (Entity entity in Level.GetEntitiesOfClass(typeof(KnightPhantom),
                     AABB.NewTemp(X, Y, Z, X, Y, Z).Grow(Sight, Sight, Sight)))
            if (!entity.Removed)
                knights.Add((KnightPhantom)entity);
        return knights;
    }

    internal void ShedShard() => Level.AddParticle(ParticleType.ParticleIconCrack,
        X + (Random.NextFloat() - 0.5) * BbWidth, Y + Random.NextFloat() * (BbHeight - 0.75) + 0.5,
        Z + (Random.NextFloat() - 0.5) * BbWidth, 0.0, -0.1, 0.0, new[] { KnightArms.PickShard(Random) });

    private protected override HomeArea MakeHome() => new(HomeRadius);

    protected override Block PickChest() => TwilightRegistry.FindBlock("dark_chest");

    protected override float GetBarShare()
    {
        if (Number != 0)
            return base.GetBarShare();
        List<KnightPhantom> knights = FindComrades();
        float health = 0.0f;
        foreach (KnightPhantom knight in knights)
            health += knight.GetHealth();
        return health / (GetMaxHealth() * Math.Max(_known, Math.Max(knights.Count, 1)));
    }

    protected override void Finish(DamageSource source, Player killer)
    {
        List<KnightPhantom> comrades = FindComrades();
        if (comrades.Count > 0)
        {
            foreach (KnightPhantom knight in comrades)
                knight.UpdateNumber();
            Bequeath(comrades[0]);
            return;
        }

        AddSpoils(s_defeatLoot, source, killer);
        base.Finish(source, killer);
        ProgressFeats.KnightsSettled.GiveNear(Level, ChestSpot, WitnessReach);
        EntityData.Set(s_isOver, true, true);
        foreach (KnightPhantom knight in FindKnights())
        {
            knight.DeathTime = 1;
            Level.BroadcastEntityEvent(knight, FadeAgainEvent, 0);
        }
    }

    protected override void ShowDeath() => _fading.Show();

    protected override void Vanish()
    {
    }

    private void FitSize()
    {
        if (IsAlive())
            SetSize(IsCharging ? ChargingWidth : Width, IsCharging ? ChargingHeight : Height);
    }
}

using System;
using ArcTwilightForest.Combat;
using ArcTwilightForest.Mobs.Goals.Flight;
using ArcTwilightForest.Mobs.Monsters.Tower;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals.Targeting;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Util.Math;
using GameEntityType = ConsolesForever.Entities.EntityType;

namespace ArcTwilightForest.Mobs.Bosses.DarkTower;

public sealed class UrGhast : ForestBoss
{
    internal const float Width = 14.0f;
    internal const float Height = 18.0f;
    private const string TantrumTag = "inTantrum";
    private const double Health = 250.0;
    private const double Sight = 128.0;
    private const int Experience = 317;
    private const int Territory = 64;
    private const int Nod = 500;
    private const float Volume = 16.0f;
    private const float Pitch = 0.5f;
    private const float PitchSpread = 0.2f;
    private const float FirstPatience = 10.0f;
    private const float Patience = 18.0f;
    private const float TantrumArmour = 10.0f;
    private const double BoltDistance = 18.0;
    private const int TrapTicks = 20;
    private const int TrapChance = 10;
    private const float TrapDamage = 7.0f;
    private const int ForgetRate = 60;
    private const int SearchRate = 100;
    private const int WeepRate = 10;
    private const float WeepDamage = 3.0f;
    private const double WeepReach = 16.0;
    private const float Meal = 2.0f;
    private const int ShortestCry = 20;
    private const int CrySpread = 30;
    private const double SinkSpeed = -0.03;
    private const double TearWidth = 0.75;

    private static EntityDataAccessor<byte> s_mood;
    private static EntityDataAccessor<byte> s_charge;

    private VolleyGoal _volley;
    private int _caught;
    private int _nextCry;
    private float _patience = FirstPatience;
    private int _charge;
    private int _lastCharge;

    public UrGhast(Level level) : base(level)
    {
        NoPhysics = true;
        ExperienceReward = Experience;
        Ring = new TrapRing(this);
        MoveControl = new DriftMoveControl(this);
    }

    internal override BossKind Boss => TwilightBosses.UrGhast;
    internal TrapRing Ring { get; }
    internal BlockPos Lookout => Home.IsIn(Level) ? Home.Center.Value : new BlockPos(this);
    internal bool IsWatching => Has(GhastMood.Watching);
    internal bool IsCharging => Has(GhastMood.Charging);
    internal bool IsInTantrum => Has(GhastMood.Tantrum);

    protected override bool IsDeathOver => DeathTime >= GhastFading.Duration;

    internal static void DefineData(ulong type)
    {
        DefineHome(type);
        s_mood = SynchedEntityData.DefineId(type, GameEntityType.Monster, EntityDataSerializers.Byte);
        s_charge = SynchedEntityData.DefineId(type, GameEntityType.Monster, EntityDataSerializers.Byte);
    }

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_mood, (byte)GhastMood.None);
        EntityData.Define(s_charge, (byte)0);
    }

    public override void RegisterGoals()
    {
        _volley = new VolleyGoal(this);
        GoalSelector.AddGoal(5, new TrapPatrolGoal(this), true);
        GoalSelector.AddGoal(7, new FaceFlightGoal(this), true);
        GoalSelector.AddGoal(7, _volley, true);
        TargetSelector.AddGoal(1, new NearestAttackableTargetGoal(this, typeof(Player), true, false, false), true);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        GetAttribute(SharedMonsterAttributes.MaxHealth).SetBaseValue(Health);
        GetAttribute(SharedMonsterAttributes.FollowRange).SetBaseValue(Sight);
        GetAttribute(SharedMonsterAttributes.KnockbackResistance).SetBaseValue(1.0);
    }

    public override void Tick()
    {
        WideMobs.Watch(this);
        if (Level.IsClientSide && IsInTantrum && GetHealth() > 0.0f)
            GhastRain.Feed();
        base.Tick();
    }

    public override void AiStep()
    {
        base.AiStep();
        if (!Level.IsClientSide)
            return;
        _lastCharge = _charge;
        _charge = unchecked((sbyte)EntityData.Get(s_charge));
        TowerDust.Show(this);
        if (IsInTantrum && GetHealth() > 0.0f)
            Level.AddParticle(TwilightGhast.Tear, X + (Random.NextDouble() - 0.5) * BbWidth * TearWidth,
                Y + Random.NextDouble() * BbHeight * 0.5, Z + (Random.NextDouble() - 0.5) * BbWidth * TearWidth, 0.0,
                0.0, 0.0, Array.Empty<int>());
    }

    public override void CustomServerAiStep()
    {
        base.CustomServerAiStep();
        if (_caught > 0)
        {
            --_caught;
            SetTarget(null);
        }

        Mark(GhastMood.Watching, GetTarget() != null && !IsInTantrum);
        Mark(GhastMood.Charging, GetTarget() != null && _volley.IsAiming);
        EntityData.Set(s_charge, unchecked((byte)_volley.Charge), true);
        SwallowGhastlings();
        if (TickCount % ForgetRate == 0)
            Ring.Forget();
        if (TickCount % SearchRate == 1)
            Ring.Search();
        if (IsInTantrum)
            Sulk();
    }

    public override bool Hurt(DamageSource source, float damage)
    {
        float health = GetHealth();
        if (!base.Hurt(source, IsInTantrum ? damage / TantrumArmour : damage))
            return false;
        if (Level.IsClientSide || HurtTime != HurtDuration || GetHealth() <= 0.0f || _caught > 0)
            return true;
        _patience -= health - GetHealth();
        if (_patience > 0.0f)
            return true;
        if (IsInTantrum)
            CalmDown();
        else
            ThrowTantrum();
        return true;
    }

    public override bool IsInvulnerableTo(DamageSource source)
    {
        if (source.GetDirectEntity() is LargeFireball && source.GetEntity() is Player)
            return false;
        return source == DamageSource.InWall || source.Fire || base.IsInvulnerableTo(source);
    }

    public override void Die(DamageSource source)
    {
        base.Die(source);
        if (!Level.IsClientSide)
            Level.AddGlobalEntity(new LightningBolt(Level, X, Y + BbHeight / 2.0, Z, true));
    }

    public override void Travel(float xxa, float yya, float zza)
    {
        if (GetHealth() > 0.0f)
            FreeFlight.Travel(this, xxa, yya, zza);
        else
            Move(MoverType.Self, 0.0, SinkSpeed, 0.0, false);
    }

    public override void Knockback(Entity attacker, float strength, double x, double z)
    {
    }

    public override bool OnLadder() => false;

    public override bool IsPushable(Entity other) => false;

    public override bool DisplayFireAnimation() => false;

    public override int GetMaxHeadXRot() => Nod;

    public override float GetSoundVolume() => Volume;

    public override float GetVoicePitch() => (Random.NextFloat() - Random.NextFloat()) * PitchSpread + Pitch;

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        tag.PutBoolean(TantrumTag, IsInTantrum);
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        Mark(GhastMood.Tantrum, tag.GetBoolean(TantrumTag));
        _patience = Patience;
    }

    internal float GetCharge(float partialTicks) => Mth.Lerp(_lastCharge, _charge, partialTicks);

    internal void Reel(double xd, double yd, double zd)
    {
        CalmDown();
        _caught = TrapTicks;
        NoPhysics = true;
        Xd = xd;
        Yd = yd;
        Zd = zd;
        if (Random.NextInt(TrapChance) == 0)
            Hurt(DamageSource.Generic, TrapDamage);
    }

    private protected override HomeArea MakeHome() => new(Territory);

    protected override Block PickChest() => TwilightRegistry.FindBlock("dark_chest");

    protected override void ShowDeath() => GhastFading.Show(this);

    protected override void Vanish()
    {
    }

    private bool Has(GhastMood mood) => ((GhastMood)EntityData.Get(s_mood) & mood) != 0;

    private void Mark(GhastMood mood, bool isOn)
    {
        var moods = (GhastMood)EntityData.Get(s_mood);
        EntityData.Set(s_mood, (byte)(isOn ? moods | mood : moods & ~mood), true);
    }

    private void CalmDown()
    {
        Mark(GhastMood.Tantrum, false);
        _patience = Patience;
    }

    private void ThrowTantrum()
    {
        Mark(GhastMood.Tantrum, true);
        _patience = Patience;
        float angle = Random.NextFloat() * Mth.PI * 2.0f;
        BlockPos ground = Level.GetHeightmapPos(new BlockPos(X + Mth.Cos(angle) * BoltDistance, Y,
            Z + Mth.Sin(angle) * BoltDistance));
        Level.AddGlobalEntity(new LightningBolt(Level, ground.X + 0.5, ground.Y, ground.Z + 0.5, true));
        Ring.CallGhastlings();
    }

    private void SwallowGhastlings()
    {
        foreach (Entity entity in Level.GetEntitiesOfClass(typeof(CarminiteGhastling), BoundingBox.Grow(1.0, 1.0, 1.0)))
        {
            ((Mob)entity).SpawnAnim();
            entity.Remove();
            Heal(Meal);
        }
    }

    private void Sulk()
    {
        SetTarget(null);
        if (--_nextCry <= 0)
        {
            PlaySound(TwilightGhast.Tantrum, GetSoundVolume(), GetVoicePitch());
            AmbientSoundTime = -GetAmbientSoundInterval();
            _nextCry = ShortestCry + Random.NextInt(CrySpread);
        }

        if (TickCount % WeepRate == 0)
            Weep();
    }

    private void Weep()
    {
        AABB below = BoundingBox.Move(0.0, -WeepReach, 0.0).Grow(0.0, WeepReach, 0.0);
        foreach (Entity player in Level.GetEntitiesOfClass(typeof(Player), below))
            if (Level.CanSeeSky(new BlockPos(player)))
                player.Hurt(TwilightDamage.GhastTear, WeepDamage);
        foreach (Entity ghastling in Level.GetEntitiesOfClass(typeof(CarminiteGhastling), below))
            ghastling.Push(0.0, 1.0, 0.0);
    }
}

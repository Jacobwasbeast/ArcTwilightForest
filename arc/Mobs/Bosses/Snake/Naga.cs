using System;
using System.Collections.Generic;
using ArcTwilightForest.Geometry;
using ArcTwilightForest.Mobs.Goals;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Mobs.Bosses;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs.Bosses.Snake;

public sealed class Naga : ForestBoss, IMultiEntityMob
{
    private const int MostSegments = 12;
    private const int HealthShares = 10;
    private const int HomeReach = 46;
    private const int HomeHeight = 7;
    private const int CurlTicks = 24;
    private const int TicksBeforeHealing = 600;
    private const int SegmentDeathGap = 12;
    private const float SegmentArmour = 2.0f / 3.0f;
    private const float StunDamageLimit = 15.0f;
    private const double Health = 120.0;
    private const double Pace = 0.5;
    private const double Attack = 5.0;
    private const double Sight = 80.0;
    private const double Weight = 0.25;
    private const float SpeedPerSegment = 0.02f;
    private const int Reward = 217;
    private const double SegmentGap = 2.0;
    private const float ShieldDamage = 4.0f;
    private const int ShieldRest = 200;
    private const byte ShieldBreakEvent = 30;

    private static readonly AttributeBoost s_normalHealth =
        new(SharedMonsterAttributes.MaxHealth, "difficulty_health_boost", 80.0, AttributeBoost.Add);

    private static readonly AttributeBoost s_hardHealth =
        new(SharedMonsterAttributes.MaxHealth, "difficulty_health_boost", 130.0, AttributeBoost.Add);

    private static EntityDataAccessor<bool> s_dazed;
    private static EntityDataAccessor<bool> s_charging;
    private static EntityDataAccessor<bool> s_stunless;

    private readonly NagaSegment[] _segments = new NagaSegment[MostSegments];
    private readonly List<Entity> _parts = new();
    private AttributeBoost _speedBoost;
    private int _segmentCount;
    private int _unhurtTicks;
    private float _stunDamage;

    public Naga(Level level) : base(level)
    {
        for (int i = 0; i < MostSegments; ++i)
            _parts.Add(_segments[i] = new NagaSegment(this));
        ExperienceReward = Reward;
        NoCulling = true;
        MaxUpStep = 2.0f;
        MoveControl = new NagaMoveControl(this);
    }

    internal override BossKind Boss => TwilightBosses.Naga;

    internal NagaMovementGoal Movement { get; private set; }

    internal NagaSegment[] Segments => _segments;

    internal bool IsDazed
    {
        get => EntityData.Get(s_dazed);
        set => EntityData.Set(s_dazed, value, true);
    }

    internal bool IsCharging
    {
        get => EntityData.Get(s_charging);
        set
        {
            EntityData.Set(s_charging, value, true);
            if (!value)
                IsStunless = false;
        }
    }

    internal bool IsStunless
    {
        get => EntityData.Get(s_stunless);
        set => EntityData.Set(s_stunless, value, true);
    }

    protected override BossBarOverlay BarOverlay => BossBarOverlay.Notched10;

    protected override bool IsDeathOver => DeathTime >= CurlTicks + NagaTrail.Ticks;

    internal bool BreaksWalls => IsCharging || !Home.Contains(this);

    internal static void DefineData(ulong type)
    {
        DefineHome(type);
        s_dazed = SynchedEntityData.DefineId(type, EntityType.Monster, EntityDataSerializers.Boolean);
        s_charging = SynchedEntityData.DefineId(type, EntityType.Monster, EntityDataSerializers.Boolean);
        s_stunless = SynchedEntityData.DefineId(type, EntityType.Monster, EntityDataSerializers.Boolean);
    }

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_dazed, false);
        EntityData.Define(s_charging, false);
        EntityData.Define(s_stunless, false);
    }

    public override void RegisterGoals()
    {
        Movement = new NagaMovementGoal(this);
        GoalSelector.AddGoal(1, new FloatGoal(this), true);
        GoalSelector.AddGoal(2, new CloseAttackGoal(this), true);
        GoalSelector.AddGoal(4, Movement, true);
        GoalSelector.AddGoal(5, new WalkHomeGoal(this, 1.0), true);
        GoalSelector.AddGoal(8, new NagaRoamGoal(this), true);
        CommonGoals.AddRevenge(this);
        TargetSelector.AddGoal(2, new NagaHuntGoal(this), true);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        SetStats(Health, Pace, Attack);
        GetAttribute(SharedMonsterAttributes.FollowRange).SetBaseValue(Sight);
        GetAttribute(SharedMonsterAttributes.KnockbackResistance).SetBaseValue(Weight);
    }

    public override MobGroupData FinalizeMobSpawn(DifficultyInstance difficulty, MobGroupData data, string name)
    {
        Difficulty setting = Level.GetDifficulty();
        if (setting == Difficulty.Easy)
            return data;
        (setting == Difficulty.Hard ? s_hardHealth : s_normalHealth).Set(this, true);
        SetHealth(GetMaxHealth());
        return data;
    }

    public override List<Entity> GetSubEntities() => _parts;

    public Level GetLevel() => Level;

    public bool Hurt(MultiEntityMobPart part, DamageSource source, float amount) =>
        ((NagaSegment)part).IsActive && Hurt(source, amount * SegmentArmour);

    public void GetInteractTooltip(MultiEntityMobPart part, EntityTooltipDataHolder holder)
    {
        GetInteractTooltip(holder);
    }

    public override void Tick()
    {
        if (Level.IsClientSide)
            ShowMood();
        WideMobs.Watch(this);
        MatchSegmentsToHealth();
        base.Tick();
        MoveSegments();
    }

    public override void CustomServerAiStep()
    {
        base.CustomServerAiStep();
        if (GetTarget() is { } target && (DistanceToSqr(target) > Sight * Sight || !IsHomeWith(target)))
            SetTarget(null);
        if (Griefing.IsAllowed(Level))
            PlowThrough();
        if (TickCount % 20 == 0 && Home.IsIn(Level) && Y < Home.Center.Value.Y - 5)
            ReturnHome();
        SkipReachedNodes();
        if (++_unhurtTicks > TicksBeforeHealing && _unhurtTicks % 20 == 0)
            Heal(1.0f);
        if (_stunDamage <= StunDamageLimit)
            return;
        Movement.CutStunShort();
        _stunDamage = 0.0f;
    }

    public override bool IsPushable(Entity entity) => false;

    public override bool IsInvulnerableTo(DamageSource source) =>
        IsAway(source.GetEntity()) || IsAway(source.GetDirectEntity()) || source.Explosion ||
        base.IsInvulnerableTo(source);

    public override bool Hurt(DamageSource source, float damage)
    {
        if (!base.Hurt(source, damage))
            return false;
        _unhurtTicks = 0;
        if (IsDazed)
            _stunDamage += (int)damage;
        return true;
    }

    public override bool DoHurtTarget(Entity target)
    {
        if (target is LivingEntity { } living && living.IsBlocking())
        {
            if (Movement.Mood == NagaMood.Charge)
                return Bounce(living);
            if (Movement.Mood == NagaMood.StunlessCharge)
                return CrackShield(living);
        }

        if (IsDazed || !base.DoHurtTarget(target))
            return false;
        float yaw = YRot * Mth.DegToRad;
        target.Push(-Mth.Sin(yaw) * 2.0f, 0.4, Mth.Cos(yaw) * 2.0f);
        target.HurtMarked = true;
        return true;
    }

    public override float GetWalkTargetValue(BlockPos pos) => Home.Contains(this) ? 0.0f : float.Epsilon;

    internal bool IsHomeWith(Entity target) => Home.Contains(this) && (target == null || Home.Contains(target));

    private protected override HomeArea MakeHome() => HomeArea.Box(HomeReach, HomeHeight);

    protected override Block PickChest() =>
        TwilightRegistry.FindBlock(Random.NextBoolean() ? "twilight_oak_chest" : "canopy_chest");

    protected override void ShowDeath()
    {
        if (DeathTime >= CurlTicks)
            NagaTrail.Draw(this, DeathTime - CurlTicks);
    }

    protected override void Vanish()
    {
        PlaySound(GetDeathSound(), GetSoundVolume() * 1.25f, GetVoicePitch() * 0.25f);
        Puff(X, Y, Z, ParticleType.ParticleLargeExplode);
    }

    private bool IsAway(Entity entity) => entity != null && !Home.Contains(entity);

    private bool Bounce(LivingEntity target)
    {
        double xd = Xd;
        double zd = Zd;
        target.Push(xd * 4.5, Yd + 0.75, zd * 4.5);
        target.HurtMarked = true;
        Push(xd * -1.25, 0.5, zd * -1.25);
        if (target is Player player)
            player.UseItem.HurtAndBreak(5, player);
        Hurt(DamageSource.Generic, 2.0f);
        Level.PlaySound(null, target.X, target.Y, target.Z, SoundEvents.ShieldBlock, SoundSource.Players, 1.0f,
            0.8f + Random.NextFloat() * 0.4f, TwilightSounds.Range);
        Movement.Daze();
        return false;
    }

    private bool CrackShield(LivingEntity target)
    {
        if (target is Player player)
        {
            ItemInstance shield = player.UseItem;
            Item item = shield.GetItem();
            shield.HurtAndBreak(10, player);
            player.Field0x738.AddCooldown(item, ShieldRest);
            player.StopUsingItem();
            Level.BroadcastEntityEvent(player, ShieldBreakEvent, 0);
        }

        target.Hurt(DamageSource.CreateMobAttack(this), ShieldDamage);
        PlaySound(SoundEvents.FoxBite, 2.0f, 0.5f);
        Movement.Circle();
        return false;
    }

    private void ShowMood()
    {
        if (IsDazed && DeathTime < 10)
            for (int i = 0; i < 5; ++i)
            {
                float angle = Random.NextInt(360) * Mth.DegToRad;
                Level.AddParticle(ParticleType.ParticleCrit, X + Mth.Cos(angle) * 1.5f, Y + 2.15,
                    Z + Mth.Sin(angle) * 1.5f, 0.0, 0.0, 0.0, Array.Empty<int>());
            }

        if (IsStunless && DeathTime <= 0)
            Level.AddParticle(ParticleType.ParticleAngryVillager, X + (Random.NextFloat() * 1.7 - 0.85) * BbWidth,
                Mth.Floor(Y) + 2.25, Z + (Random.NextFloat() * 1.7 - 0.85) * BbWidth, 0.0, 0.0, 0.0,
                Array.Empty<int>());
    }

    private void MatchSegmentsToHealth()
    {
        float share = GetMaxHealth() / HealthShares;
        int wanted = GetHealth() > 0.0f ? Math.Clamp((int)(GetHealth() / share) + 2, 0, MostSegments) : 0;
        if (wanted == _segmentCount)
            return;
        for (int i = wanted; i < _segmentCount; ++i)
            _segments[i].Wither((_segmentCount - i) * SegmentDeathGap);
        for (int i = 0; i < wanted; ++i)
            if (!_segments[i].IsActive || wanted > _segmentCount)
                _segments[i].Grow(i);
        _segmentCount = wanted;
        if (Level.IsClientSide || wanted == 0)
            return;
        _speedBoost?.Set(this, false);
        _speedBoost = new AttributeBoost(SharedMonsterAttributes.MovementSpeed, "segment_speed_boost",
            (float)MostSegments / wanted * SpeedPerSegment, AttributeBoost.Add);
        _speedBoost.Set(this, true);
    }

    private void MoveSegments()
    {
        Entity leader = this;
        for (int i = 0; i < MostSegments; ++i)
        {
            NagaSegment segment = _segments[i];
            segment.Advance();
            float angle = (leader.YRot + 180.0f) * Mth.DegToRad;
            double pull = IsAlive() ? 0.05 + 0.5 / (i + 1) : 0.0;
            double lift = segment.IsInWall() ? 2.0 * pull : 0.0;
            var way = new Vector3d(segment.X - leader.X, segment.Y - leader.Y, segment.Z - leader.Z).Normalize();
            way = (way + new Vector3d(-Mth.Sin(angle) * pull, lift, Mth.Cos(angle) * pull)).Normalize();
            segment.Turn(leader.X + SegmentGap * way.X, leader.Y + SegmentGap * way.Y, leader.Z + SegmentGap * way.Z,
                (float)(Math.Atan2(way.Z, way.X) * Mth.RadToDeg) + 90.0f,
                -(float)(Math.Atan2(way.Y, Math.Sqrt(way.X * way.X + way.Z * way.Z)) * Mth.RadToDeg));
            leader = segment;
        }
    }

    private void PlowThrough()
    {
        AABB box = BoundingBox;
        var low = new BlockPos(box.MinX - 0.75, box.MinY + (BreaksWalls ? 1.01 : 0.5), box.MinZ - 0.75);
        var high = new BlockPos(box.MaxX + 0.75, box.MaxY + 1.0, box.MaxZ + 0.75);
        if (!Level.HasChunksAt(low, high))
            return;
        foreach (BlockPos pos in BlockBox.Each(low, high))
        {
            BlockState state = Level.GetBlockState(pos);
            bool isLeaf = state.GetMaterial() == Material.Leaves;
            if (isLeaf || (BreaksWalls && Griefing.CanBreak(Level, pos, state)))
                Level.DestroyBlock(pos, !isLeaf);
        }
    }

    private void ReturnHome()
    {
        BlockPos center = Home.Center.Value;
        TeleportTo(center.X, center.Y, center.Z);
        GetNavigation().Stop();
    }

    private void SkipReachedNodes()
    {
        Path path = GetNavigation().Path;
        double reach = BbWidth * 4.0;
        while (path != null && !path.IsDone())
        {
            Vec3 next = path.GetNextEntityPos(this);
            double dx = next.X - X;
            double dz = next.Z - Z;
            if (dx * dx + dz * dz >= reach * reach)
                return;
            path.Advance();
        }
    }
}

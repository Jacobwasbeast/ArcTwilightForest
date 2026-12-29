using System.Collections.Generic;
using Arc.Api.Tags;
using Arc.Api.Util;
using ArcTwilightForest.Combat;
using ArcTwilightForest.Geometry;
using ArcTwilightForest.Mobs.Goals;
using ArcTwilightForest.Mobs.Monsters.Ice;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Control;
using ConsolesForever.Entities.Ai.Goals.Combat;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;
using GameEntityType = ConsolesForever.Entities.EntityType;

namespace ArcTwilightForest.Mobs.Bosses.AuroraPalace;

public sealed class SnowQueen : ForestBoss, IMultiEntityMob
{
    private const double Health = 200.0;
    private const double Pace = 0.23;
    private const double Attack = 7.0;
    private const double Sight = 40.0;
    private const double Steadiness = 0.75;
    private const int Experience = 317;
    private const int Territory = 20;
    private const int FlightTurn = 10;
    private const double Weight = 0.05;
    private const int IceCount = 7;
    private const float IceSpacing = 60.0f;
    private const float IceSpin = 5.0f;
    private const double IceLift = 0.1;
    private const double IceReach = 2.0;
    private const double Toss = 0.4;
    private const int MostSummons = 6;
    private const int FewestDrops = 2;
    private const int DropSpread = 3;
    private const int BeamPatience = 25;
    private const float BreathDamage = 4.0f;
    private const int SummonAttempts = 100;
    private const int CrystalLife = 600;
    private const double MinionWidth = 32.0;
    private const double MinionHeight = 16.0;

    private static readonly Tag<Block> s_ice = TagRegistry.Block(new Identifier("minecraft:ice"));
    private static EntityDataAccessor<bool> s_breathing;
    private static EntityDataAccessor<byte> s_phase;

    private readonly List<Entity> _parts = new();
    private int _drops;
    private int _dropsWanted;
    private int _beamDamage;

    public SnowQueen(Level level) : base(level)
    {
        for (int i = 0; i < IceCount; ++i)
        {
            Ice[i] = new IceShield(this);
            _parts.Add(Ice[i]);
        }

        ExperienceReward = Experience;
        SummonsLeft = MostSummons;
        MoveControl = new FlyingMoveControl(this, FlightTurn, true);
        SetNoGravity(true);
    }

    internal override BossKind Boss => TwilightBosses.SnowQueen;
    internal IceShield[] Ice { get; } = new IceShield[IceCount];
    internal QueenPhase Phase => (QueenPhase)EntityData.Get(s_phase);
    internal int SummonsLeft { get; private set; }

    internal bool IsBreathing
    {
        get => EntityData.Get(s_breathing);
        set => EntityData.Set(s_breathing, value, true);
    }

    internal static void DefineData(ulong type)
    {
        DefineHome(type);
        s_breathing = SynchedEntityData.DefineId(type, GameEntityType.Monster, EntityDataSerializers.Boolean);
        s_phase = SynchedEntityData.DefineId(type, GameEntityType.Monster, EntityDataSerializers.Byte);
    }

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_breathing, false);
        EntityData.Define(s_phase, (byte)QueenPhase.Summon);
    }

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(1, new SummonGoal(this), true);
        GoalSelector.AddGoal(2, new DropGoal(this), true);
        GoalSelector.AddGoal(3, new BeamGoal(this), true);
        GoalSelector.AddGoal(5, new WalkHomeGoal(this, HomePace), true);
        GoalSelector.AddGoal(6, new MeleeAttackGoal(this, 1.0, true), true);
        CommonGoals.AddLooking(this, 8);
        CommonGoals.AddHunting(this);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        GetAttributes().RegisterAttribute(SharedMonsterAttributes.FlyingSpeed).SetBaseValue(Pace);
        SetStats(Health, Pace, Attack);
        GetAttribute(SharedMonsterAttributes.FollowRange).SetBaseValue(Sight);
        GetAttribute(SharedMonsterAttributes.KnockbackResistance).SetBaseValue(Steadiness);
    }

    public override void Tick()
    {
        if (!Level.IsClientSide)
            Yd -= Weight;
        base.Tick();
        MoveIce();
        if (!Level.IsClientSide)
            ShoveIntruders();
    }

    public override void AiStep()
    {
        base.AiStep();
        if (Level.IsClientSide)
            QueenFrost.Show(this);
    }

    public override void CustomServerAiStep()
    {
        base.CustomServerAiStep();
        if (Phase == QueenPhase.Summon && SummonsLeft == 0 && CountMinions() == 0)
        {
            _drops = 0;
            _dropsWanted = FewestDrops + Random.NextInt(DropSpread);
            Begin(QueenPhase.Drop);
        }
        else if (Phase == QueenPhase.Drop && _drops >= _dropsWanted)
        {
            _beamDamage = 0;
            Begin(QueenPhase.Beam);
        }
        else if (Phase == QueenPhase.Beam && _beamDamage >= BeamPatience)
        {
            SummonsLeft = MostSummons;
            Begin(QueenPhase.Summon);
        }
    }

    public override bool Hurt(DamageSource source, float damage)
    {
        if (!base.Hurt(source, damage))
            return false;
        if (Phase == QueenPhase.Beam)
            _beamDamage += (int)damage;
        return true;
    }

    public override bool DoHurtTarget(Entity target) => MobStrike.Hit(this, target,
        Phase == QueenPhase.Drop ? ForestStrike.Squish(this) : DamageSource.CreateMobAttack(this), null);

    public override List<Entity> GetSubEntities() => _parts;

    public override bool IsPushable(Entity other) => false;

    public Level GetLevel() => Level;

    public bool Hurt(MultiEntityMobPart part, DamageSource source, float amount)
    {
        if (source.GetDirectEntity() is AbstractRotatedItemProjectile arrow && arrow.GetPierceLevel() > 0)
            return true;
        part.PlaySound(TwilightQueen.Break, 1.0f, ((Random.NextFloat() - Random.NextFloat()) * 0.7f + 1.0f) * 2.0f);
        return false;
    }

    public void GetInteractTooltip(MultiEntityMobPart part, EntityTooltipDataHolder holder)
    {
    }

    internal int CountMinions() => Level.GetEntitiesOfClass(typeof(IceCrystal),
        AABB.NewTemp(X, Y, Z, X + 1.0, Y + 1.0, Z + 1.0).Grow(MinionWidth, MinionHeight, MinionWidth)).Count;

    internal void CountDrop() => ++_drops;

    internal void SummonMinion(LivingEntity target)
    {
        var crystal = new IceCrystal(Level);
        crystal.MoveTo(X, Y, Z, 0.0f, 0.0f);
        Level.AddEntity(crystal);
        for (int i = 0; i < SummonAttempts; ++i)
            if (Home.IsIn(Level)
                    ? Send(crystal, Home.Center.Value, 3.0, 2.0)
                    : Send(crystal, new BlockPos(target), 6.0, 8.0))
                break;
        crystal.SetTarget(target);
        crystal.LiveFor(CrystalLife);
        --SummonsLeft;
    }

    internal void BreatheOn(Entity victim) => victim.Hurt(ForestStrike.Chill(this), BreathDamage);

    internal void SmashIce(AABB box)
    {
        if (!Griefing.IsAllowed(Level))
            return;
        foreach (BlockPos pos in BlockBox.Each(new BlockPos(box.MinX, box.MinY, box.MinZ),
                     new BlockPos(box.MaxX, box.MaxY, box.MaxZ)))
            if (s_ice.Contains(Level.GetBlockState(pos).GetBlock()))
                Level.DestroyBlock(pos, false);
    }

    private protected override HomeArea MakeHome() => new(Territory);

    protected override Block PickChest() => TwilightRegistry.FindBlock("twilight_oak_chest");

    protected override void ShowDeath() => QueenFrost.Fade(this);

    private bool Send(IceCrystal crystal, BlockPos center, double width, double height) => crystal.RandomTeleport(
        center.X + Random.NextGaussian() * width, center.Y + Random.NextGaussian() * height,
        center.Z + Random.NextGaussian() * width);

    private void Begin(QueenPhase phase) => EntityData.Set(s_phase, (byte)phase, true);

    private void MoveIce()
    {
        for (int i = 0; i < IceCount - 1; ++i)
        {
            float angle = (IceSpacing * i + TickCount * IceSpin) * Mth.DegToRad;
            Ice[i].Advance(X + Mth.Cos(angle), Y + IceLift, Z + Mth.Sin(angle));
        }

        Ice[IceCount - 1].Advance(X, Y - 1.0, Z);
    }

    private void ShoveIntruders()
    {
        List<Entity> near = Level.GetEntities(this, BoundingBox.Grow(IceReach, IceReach, IceReach), null);
        foreach (Entity entity in near)
            if (entity is not IceShield && entity.IsPushable(this))
                foreach (IceShield ice in Ice)
                    if (ice.Touches(entity))
                        Shove(ice, entity);
    }

    private void Shove(IceShield ice, Entity entity)
    {
        entity.Push(ice);
        if (entity is not LivingEntity || !DoHurtTarget(entity))
            return;
        entity.Yd += Toss;
        entity.HurtMarked = true;
        PlaySound(TwilightQueen.Attack, 1.0f, 1.0f);
    }
}

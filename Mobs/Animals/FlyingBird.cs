using System;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Attributes;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs.Animals;

public abstract class FlyingBird : ForestBird
{
    private const double Sinking = 0.6;
    private const double Pace = 0.2;
    private const float TakeoffVolume = 0.05f;
    private const int RestlessChance = 200;
    private const int NewGoalChance = 30;
    private const int LandingChance = 10;
    private const int LowFlightTime = 100;
    private const int GoalSpread = 7;
    private const int GoalRise = 6;
    private const int ShortDrop = 2;
    private const int LongDrop = 4;
    private const double CloseEnough = 4.0;
    private const double SideSpeed = 0.5;
    private const double RiseSpeed = 0.7;
    private const double Steering = 0.1;
    private const double WaterLift = 0.1;
    private const float QuarterTurn = 90.0f;
    private const float Thrust = 0.5f;

    private static readonly GroundTaste s_taste = new(200.0f, 15.0f, 9.0f);

    private BlockPos? _goal;
    private int _flightTime;

    protected FlyingBird(Level level) : base(level)
    {
        MaxUpStep = 1.0f;
    }

    internal override bool IsLanded => EntityData.Get(LandedData);

    protected abstract EntityDataAccessor<bool> LandedData { get; }

    protected abstract bool IsSpooked { get; }

    private protected abstract Bait Bait { get; }

    private bool HasWaterBelow =>
        IsInWater() || Level.GetLiquidBlockState(new BlockPos(this).Below()).GetMaterial().IsLiquid();

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(LandedData, true);
    }

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(0, new FloatGoal(this), true);
        GoalSelector.AddGoal(0, new PanicGoal(this, 1.5), true);
        GoalSelector.AddGoal(3, new TemptGoal(this, 1.0, Bait.Items, true), true);
        GoalSelector.AddGoal(5, new WaterAvoidingRandomStrollGoal(this, 1.0), true);
        GoalSelector.AddGoal(6, new LookAtPlayerGoal(this, typeof(Player), 6.0f), true);
        GoalSelector.AddGoal(7, new RandomLookAroundGoal(this), true);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        GetAttribute(SharedMonsterAttributes.MovementSpeed).SetBaseValue(Pace);
    }

    public override float GetWalkTargetValue(BlockPos pos) => s_taste.Rate(Level, pos);

    public override void Tick()
    {
        base.Tick();
        if (!IsLanded)
            Yd *= Sinking;
    }

    public override void CustomServerAiStep()
    {
        base.CustomServerAiStep();
        if (IsLanded)
            Rest();
        else
            Fly();
    }

    public override bool IsPushable(Entity entity) => false;

    public override void PushEntities()
    {
    }

    public override void DoPush(Entity entity)
    {
    }

    public override bool IsIgnoringBlockTriggers() => true;

    public override bool CanRide(Entity vehicle) => false;

    public override bool IsBaby() => false;

    private void Rest()
    {
        _flightTime = 0;
        bool isRestless = Random.NextInt(RestlessChance) == 0 && !CanLandOn(new BlockPos(this).Below());
        if (!IsSpooked && !HasWaterBelow && !isRestless)
            return;
        EntityData.Set(LandedData, false, true);
        PlaySound(TwilightAnimals.BirdTakeoff, TakeoffVolume, GetVoicePitch());
    }

    private void Fly()
    {
        _flightTime++;
        if (_goal is { } old && (!Level.IsEmptyBlock(old) || old.Y <= 0))
            _goal = null;
        if (HasWaterBelow)
        {
            _flightTime = 0;
            Yd = WaterLift;
        }

        if (_goal is not { } goal || Random.NextInt(NewGoalChance) == 0 || goal.DistSqr(X, Y, Z) < CloseEnough)
        {
            goal = new BlockPos(X + Random.NextInt(GoalSpread) - Random.NextInt(GoalSpread),
                Y + Random.NextInt(GoalRise) - (_flightTime < LowFlightTime ? ShortDrop : LongDrop),
                Z + Random.NextInt(GoalSpread) - Random.NextInt(GoalSpread));
            _goal = goal;
        }

        Xd += (Math.Sign(goal.X + 0.5 - X) * SideSpeed - Xd) * Steering;
        Yd += (Math.Sign(goal.Y + 0.1 - Y) * RiseSpeed - Yd) * Steering;
        Zd += (Math.Sign(goal.Z + 0.5 - Z) * SideSpeed - Zd) * Steering;
        Zza = Thrust;
        float heading = (float)Math.Atan2(Zd, Xd) * Mth.RadToDeg - QuarterTurn;
        YRot += Mth.WrapDegrees(heading - YRot);
        if (Random.NextInt(LandingChance) != 0 || !CanLandOn(new BlockPos(this).Below()))
            return;
        EntityData.Set(LandedData, true, true);
        Yd = 0.0;
    }

    private bool CanLandOn(BlockPos pos)
    {
        BlockState state = Level.GetBlockState(pos);
        return state.GetMaterial() != Material.Air && (GroundTaste.IsLeaves(state) ||
            state.GetBlockFaceShape(Level, pos, Direction.UP) == BlockFaceShape.Solid);
    }
}

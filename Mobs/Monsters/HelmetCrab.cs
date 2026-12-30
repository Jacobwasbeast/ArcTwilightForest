using ArcTwilightForest.Mobs.Goals;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals.Combat;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcTwilightForest.Mobs.Monsters;

public sealed class HelmetCrab : ForestArthropod
{
    private const string BlueTag = "blue";
    private const double Health = 13.0;
    private const double Pace = 0.28;
    private const double Pinch = 3.0;
    private const double Helmet = 6.0;
    private const float Leap = 0.28f;
    private const float Eyes = 0.45f;
    private const int BlueChance = 10000;
    private const float FullTurn = 360.0f;
    private const float HalfTurn = 180.0f;

    private static EntityDataAccessor<bool> s_blue;

    private float _helmetYaw;
    private float _oldHelmetYaw;

    public HelmetCrab(Level level) : base(level)
    {
    }

    internal override MobKind Kind => LairMonsters.HelmetCrab;

    internal bool IsBlue
    {
        get => EntityData.Get(s_blue);
        private set => EntityData.Set(s_blue, value, true);
    }

    internal static void DefineData(ulong type) =>
        s_blue = SynchedEntityData.DefineId(type, EntityType.Monster, EntityDataSerializers.Boolean);

    internal float GetHelmetYaw(float partialTick) => _oldHelmetYaw + (_helmetYaw - _oldHelmetYaw) * partialTick;

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(0, new FloatGoal(this), true);
        GoalSelector.AddGoal(1, new WatchTargetGoal(this), true);
        GoalSelector.AddGoal(2, new LeapAtTargetGoal(this, Leap), true);
        GoalSelector.AddGoal(3, new MeleeAttackGoal(this, 1.0, false), true);
        GoalSelector.AddGoal(6, new RandomStrollGoal(this, 1.0), true);
        CommonGoals.AddLooking(this, 7);
        CommonGoals.AddHunting(this);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        SetStats(Health, Pace, Pinch);
        GetAttribute(SharedMonsterAttributes.Armor).SetBaseValue(Helmet);
    }

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_blue, false);
    }

    public override float GetEyeHeight() => Eyes;

    public override void Tick()
    {
        base.Tick();
        if (!Level.IsClientSide)
            return;
        _oldHelmetYaw = _helmetYaw;
        _helmetYaw = YHeadRotO;
        while (_helmetYaw - _oldHelmetYaw < -HalfTurn)
            _oldHelmetYaw -= FullTurn;
        while (_helmetYaw - _oldHelmetYaw >= HalfTurn)
            _oldHelmetYaw += FullTurn;
    }

    public override MobGroupData FinalizeMobSpawn(DifficultyInstance difficulty, MobGroupData data, string name)
    {
        IsBlue = Random.NextInt(BlueChance) == 0;
        return base.FinalizeMobSpawn(difficulty, data, name);
    }

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        tag.PutBoolean(BlueTag, IsBlue);
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        IsBlue = tag.GetBoolean(BlueTag);
    }
}

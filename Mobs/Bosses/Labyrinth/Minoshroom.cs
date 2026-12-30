using System;
using ArcTwilightForest.Combat;
using ArcTwilightForest.Gear;
using ArcTwilightForest.Mobs.Goals;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Ai.Goals.Combat;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Mobs.Bosses.Labyrinth;

public sealed class Minoshroom : ForestBoss, ICharger
{
    private const int HomeRadius = 20;
    private const double Health = 120.0;
    private const double Pace = 0.25;
    private const double Attack = 2.0;
    private const double Weight = 0.5;
    private const double ChargePace = 1.5;
    private const double ChargeExtraRange = 9.0;
    private const double ChargeReach = 5.0;
    private const float ChargeStride = 0.6f;
    private const int Reward = 100;
    private const float FullRear = 6.0f;
    private const float RearShare = 12.0f;

    private static EntityDataAccessor<bool> s_charging;
    private static EntityDataAccessor<int> s_windup;

    private float _rear;
    private float _oldRear;
    private bool _wasRearing;

    public Minoshroom(Level level) : base(level)
    {
        ExperienceReward = Reward;
        SetDropChance(EquipmentSlot.Mainhand, 0.0f);
    }

    bool ICharger.IsCharging
    {
        get => EntityData.Get(s_charging);
        set => EntityData.Set(s_charging, value, true);
    }

    internal static SoundEvent AttackSound { get; private set; }

    internal static SoundEvent SlamSound { get; private set; }

    internal override BossKind Boss => TwilightBosses.Minoshroom;

    internal int SlamWindup
    {
        get => EntityData.Get(s_windup);
        set => EntityData.Set(s_windup, value, true);
    }

    protected override float StepPitch => 0.8f;

    internal static void Register(ulong type)
    {
        AttackSound = MobVoice.Sound("minoshroom", "attack");
        SlamSound = MobVoice.Sound("minoshroom", "slam");
        DefineHome(type);
        s_charging = SynchedEntityData.DefineId(type, EntityType.Monster, EntityDataSerializers.Boolean);
        s_windup = SynchedEntityData.DefineId(type, EntityType.Monster, EntityDataSerializers.Int);
    }

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_charging, false);
        EntityData.Define(s_windup, 0);
    }

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(0, new FloatGoal(this), true);
        GoalSelector.AddGoal(1, new GroundSlamGoal(this), true);
        GoalSelector.AddGoal(2, new ChargeGoal(this, ChargePace)
        {
            ExtraRangeSqr = ChargeExtraRange, ReachSqr = ChargeReach, BreaksBlocks = true
        }, true);
        GoalSelector.AddGoal(3, new MeleeAttackGoal(this, 1.0, false), true);
        GoalSelector.AddGoal(5, new WalkHomeGoal(this, HomePace), true);
        CommonGoals.AddIdling(this, 6, 7);
        CommonGoals.AddHunting(this, false);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        SetStats(Health, Pace, Attack);
        GetAttribute(SharedMonsterAttributes.KnockbackResistance).SetBaseValue(Weight);
    }

    public override MobGroupData FinalizeMobSpawn(DifficultyInstance difficulty, MobGroupData data, string name)
    {
        data = base.FinalizeMobSpawn(difficulty, data, name);
        PopulateDefaultEquipmentSlots(difficulty);
        PopulateDefaultEquipmentEnchantments(difficulty);
        return data;
    }

    public override void PopulateDefaultEquipmentSlots(DifficultyInstance difficulty)
    {
        base.PopulateDefaultEquipmentSlots(difficulty);
        SetItemSlot(EquipmentSlot.Mainhand, new ItemInstance(TwilightGear.DiamondMinotaurAxe));
    }

    public override bool DoHurtTarget(Entity target) =>
        MobStrike.Hit(this, target, ForestStrike.Axing(this), AttackSound);

    public override void Tick()
    {
        base.Tick();
        if (Level.IsClientSide)
            Rear();
    }

    public override void AiStep()
    {
        base.AiStep();
        if (EntityData.Get(s_charging))
            AnimationSpeed += ChargeStride;
    }

    internal float GetRear(float partialTick) => (_oldRear + (_rear - _oldRear) * partialTick) / FullRear;

    private protected override HomeArea MakeHome() => new(HomeRadius);

    protected override Block PickChest() => TwilightRegistry.FindBlock("mangrove_chest");

    private void Rear()
    {
        _oldRear = _rear;
        int windup = SlamWindup;
        if (windup > 0)
        {
            _rear = Math.Min(_rear + RearShare / windup * FullRear, FullRear);
            _wasRearing = true;
            return;
        }

        _rear = Math.Max(_rear - 1.0f, 0.0f);
        if (!_wasRearing)
            return;
        _wasRearing = false;
        GroundSlamGoal.ShowDust(this);
    }
}

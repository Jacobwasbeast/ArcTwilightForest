using ArcTwilightForest.Combat;
using ArcTwilightForest.Gear;
using ArcTwilightForest.Mobs.Goals;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals.Combat;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using GameItems = ConsolesForever.Items.Items;

namespace ArcTwilightForest.Mobs.Monsters;

public sealed class Minotaur : ForestMonster, ICharger
{
    private const double Health = 30.0;
    private const double Pace = 0.25;
    private const double Attack = 2.0;
    private const double ChargePace = 1.5;
    private const float ChargeStride = 0.6f;
    private const int AxeRolls = 10;

    private static EntityDataAccessor<bool> s_charging;

    public Minotaur(Level level) : base(level)
    {
    }

    bool ICharger.IsCharging
    {
        get => EntityData.Get(s_charging);
        set => EntityData.Set(s_charging, value, true);
    }

    internal override MobKind Kind => TwilightMonsters.Minotaur;

    protected override float StepPitch => 0.8f;

    internal static void DefineData(ulong type) =>
        s_charging = SynchedEntityData.DefineId(type, EntityType.Monster, EntityDataSerializers.Boolean);

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(0, new FloatGoal(this), true);
        GoalSelector.AddGoal(2, new ChargeGoal(this, ChargePace), true);
        GoalSelector.AddGoal(3, new MeleeAttackGoal(this, 1.0, false), true);
        CommonGoals.AddIdling(this, 6, 7);
        CommonGoals.AddHunting(this, false);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        SetStats(Health, Pace, Attack);
    }

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_charging, false);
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
        bool isLucky = Random.NextInt(AxeRolls) < difficulty.EffectiveDifficulty + 1.0f;
        SetItemSlot(EquipmentSlot.Mainhand,
            new ItemInstance(isLucky ? TwilightGear.GoldMinotaurAxe : GameItems.GoldenAxe));
    }

    public override bool DoHurtTarget(Entity target) =>
        MobStrike.Hit(this, target, ForestStrike.Axing(this), TwilightMonsters.MinotaurAttack);

    public override void AiStep()
    {
        base.AiStep();
        if (EntityData.Get(s_charging))
            AnimationSpeed += ChargeStride;
    }
}

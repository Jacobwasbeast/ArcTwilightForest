using Arc.Api.Tags;
using ArcTwilightForest.Combat;
using ArcTwilightForest.Gear;
using ArcTwilightForest.Mobs.Goals;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals.Combat;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs.Monsters.Giants;

public class GiantMiner : ForestMonster
{
    private const double Health = 80.0;
    private const double Pace = 0.23;
    private const double Attack = 2.0;
    private const double Sight = 40.0;
    private const float Step = 1.2f;
    private const double CrowdWidth = 100.0;
    private const double CrowdHeight = 10.0;
    private const int Crowd = 5;

    private static readonly Tag<Block> s_ground = TagRegistry.Block(TwilightRegistry.Id("giants_spawnable_on"));

    public GiantMiner(Level level) : base(level)
    {
        MaxUpStep = Step;
        foreach (EquipmentSlot slot in EquipmentSlot.Slots)
            SetDropChance(slot, 0.0f);
    }

    internal override MobKind Kind => GiantMonsters.Miner;

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(1, new FloatGoal(this), true);
        GoalSelector.AddGoal(4, new MeleeAttackGoal(this, 1.0, false), true);
        CommonGoals.AddIdling(this, 5, 6);
        CommonGoals.AddHunting(this);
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
        PopulateDefaultEquipmentSlots(difficulty);
        return data;
    }

    public override void PopulateDefaultEquipmentSlots(DifficultyInstance difficulty) =>
        SetItemSlot(EquipmentSlot.Mainhand, new ItemInstance(TwilightGear.GiantPickaxe));

    public override bool DoHurtTarget(Entity target) =>
        MobStrike.Hit(this, target, ForestStrike.Squash(this), null);

    public override int GetMaxSpawnClusterSize() => 1;

    public override bool CanRide(Entity vehicle) => false;

    public override bool CheckSpawnRules() => s_ground.Contains(Level.GetBlock(new BlockPos(this).Below())) &&
        Level.GetEntitiesOfClass(typeof(GiantMiner), BoundingBox.Grow(CrowdWidth, CrowdHeight, CrowdWidth)).Count <
        Crowd;
}

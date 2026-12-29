using ArcTwilightForest.Mobs.Goals;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Ai.Goals.Combat;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs.Monsters.Tower;

public sealed class CarminiteGolem : ForestMonster
{
    private const double Health = 40.0;
    private const double Pace = 0.25;
    private const double Attack = 9.0;
    private const double Armour = 2.0;
    private const double Lift = 0.4;
    private const int SwingTicks = 10;
    private const int Group = 2;
    private const float WatchRange = 6.0f;

    private int _swing;

    public CarminiteGolem(Level level) : base(level) => SetPathfindingMalus(BlockPathTypes.Water, -1.0f);

    internal override MobKind Kind => TowerMonsters.Golem;

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(1, new MeleeAttackGoal(this, 1.0, false), true);
        GoalSelector.AddGoal(2, new WaterAvoidingRandomStrollGoal(this, 1.0), true);
        GoalSelector.AddGoal(3, new LookAtPlayerGoal(this, typeof(Player), WatchRange), true);
        GoalSelector.AddGoal(3, new RandomLookAroundGoal(this), true);
        CommonGoals.AddHunting(this);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        SetStats(Health, Pace, Attack);
        GetAttribute(SharedMonsterAttributes.Armor).SetBaseValue(Armour);
    }

    public override int GetMaxSpawnClusterSize() => Group;

    public override void PlayStepSound(BlockPos pos, Block block) => PlaySound(Kind.Voice.Step, 1.0f, 1.0f);

    public override bool DoHurtTarget(Entity target)
    {
        if (!base.DoHurtTarget(target))
            return false;
        Level.BroadcastEntityEvent(this, (byte)EntityEvent.StartAttacking, 0);
        PlaySound(TowerMonsters.GolemPunch, 1.0f, 1.0f);
        target.Push(0.0, Lift, 0.0);
        return true;
    }

    public override void AiStep()
    {
        base.AiStep();
        if (_swing > 0)
            --_swing;
        if (Level.IsClientSide)
            TowerDust.Show(this);
    }

    public override void HandleEntityEvent(byte @event, int data)
    {
        if (@event == (byte)EntityEvent.StartAttacking)
            _swing = SwingTicks;
        else
            base.HandleEntityEvent(@event, data);
    }

    internal float GetSwing(float partialTicks) => _swing > 0 ? _swing - partialTicks : 0.0f;
}

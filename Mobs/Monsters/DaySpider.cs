using ArcTwilightForest.Mobs.Goals;
using ConsolesForever.Entities.Ai.Goals.Combat;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Mobs.Golems;
using ConsolesForever.Entities.Mobs.Monsters;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs.Monsters;

public abstract class DaySpider : ForestSpider
{
    private const float Leap = 0.4f;
    private const double StrollSpeed = 0.8;

    protected DaySpider(Level level) : base(level)
    {
    }

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(1, new FloatGoal(this), true);
        GoalSelector.AddGoal(3, new LeapAtTargetGoal(this, Leap), true);
        GoalSelector.AddGoal(4, new MeleeAttackGoal(this, 1.0, true), true);
        GoalSelector.AddGoal(5, new WaterAvoidingRandomStrollGoal(this, StrollSpeed), true);
        CommonGoals.AddLooking(this, 6);
        CommonGoals.AddHunting(this);
        TargetSelector.AddGoal(3, new SpiderTargetGoal(this, typeof(VillagerGolem)), true);
    }

    public override bool IsDarkEnoughToSpawn() => SpawnRules.IsInHedgeMaze(this) || base.IsDarkEnoughToSpawn();
}

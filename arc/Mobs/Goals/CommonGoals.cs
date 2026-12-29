using System;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Ai.Goals.Targeting;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;

namespace ArcTwilightForest.Mobs.Goals;

internal static class CommonGoals
{
    private const float Sight = 8.0f;

    internal static void AddIdling(PathfinderMob mob, int strollPriority, int lookPriority)
    {
        mob.GoalSelector.AddGoal(strollPriority, new WaterAvoidingRandomStrollGoal(mob, 1.0), true);
        AddLooking(mob, lookPriority);
    }

    internal static void AddLooking(Mob mob, int priority)
    {
        mob.GoalSelector.AddGoal(priority, new LookAtPlayerGoal(mob, typeof(Player), Sight), true);
        mob.GoalSelector.AddGoal(priority, new RandomLookAroundGoal(mob), true);
    }

    internal static void AddRevenge(PathfinderMob mob, bool alertsOthers = false) =>
        mob.TargetSelector.AddGoal(1, new HurtByTargetGoal(mob, alertsOthers, Array.Empty<ulong>()), true);

    internal static void AddHunting(PathfinderMob mob, bool mustSee = true)
    {
        AddRevenge(mob);
        mob.TargetSelector.AddGoal(2, new NearestAttackableTargetGoal(mob, typeof(Player), mustSee, false, false),
            true);
    }
}

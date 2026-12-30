using Arc;
using ArcTwilightForest.Landmarks.LichTowers;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Mobs;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(PathfinderMob))]
public static class LeashedGuardHooks
{
    [WrapCall("TickLeash", "PathNavigation::MoveTo", ExpectedMatches = 1)]
    public static bool ReturningToPost(PathNavigation navigation, ref double x, ref double y, ref double z,
        ref double speed, ref bool result) => !LeashedGuards.IsGuard(navigation.Mob);
}

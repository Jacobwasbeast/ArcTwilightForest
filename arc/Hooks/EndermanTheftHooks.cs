using Arc;
using ArcTwilightForest.Terrain;
using ConsolesForever.Entities.Mobs.Monsters;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(EndermanTakeBlockGoal))]
public static class EndermanTheftHooks
{
    [Inject("CanUse", At.Head)]
    public static void Stealing(EndermanTakeBlockGoal self, ref CallbackInfo ci, ref bool result)
    {
        if (self.EnderMan.Level.Dimension is not TwilightDimension)
            return;
        result = false;
        ci.Cancel();
    }
}

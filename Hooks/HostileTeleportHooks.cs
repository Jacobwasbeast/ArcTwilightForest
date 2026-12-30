using Arc;
using ArcTwilightForest.Mobs.Mounts;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(Entity))]
public static class HostileTeleportHooks
{
    [Inject("StopRidingBeforeTeleport", At.Head)]
    public static void KeepHeld(Entity self, ref CallbackInfo ci)
    {
        if (self is Player player && HostileGrip.IsHeld(player))
            ci.Cancel();
    }
}

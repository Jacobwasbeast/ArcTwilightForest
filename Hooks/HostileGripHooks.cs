using Arc;
using ArcTwilightForest.Mobs.Mounts;
using ConsolesForever.Entities.Players;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(Player))]
public static class HostileGripHooks
{
    [Inject("RideTick", At.Head)]
    public static void KeepSeated(Player self, ref CallbackInfo ci)
    {
        if (HostileGrip.IsHeld(self))
            self.SetSneaking(false);
    }
}

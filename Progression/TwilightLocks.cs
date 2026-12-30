using Arc.Api.Event.Lifecycle;

namespace ArcTwilightForest.Progression;

internal static class TwilightLocks
{
    internal static void Register()
    {
        ProgressionRule.Register();
        LockView.Register();
        BiomeLock.Register();
        LandmarkLock.Register();
        GuardNotice.Register();
        AreaGuard.Register();
        ServerTickEvents.EndWorldTick.Register(LockKeeper.Tick);
    }
}

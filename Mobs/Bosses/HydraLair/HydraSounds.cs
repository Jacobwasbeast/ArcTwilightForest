using ConsolesForever.Sounds;

namespace ArcTwilightForest.Mobs.Bosses.HydraLair;

internal static class HydraSounds
{
    internal static SoundEvent Roar { get; private set; }
    internal static SoundEvent Shoot { get; private set; }
    internal static SoundEvent ShootFire { get; private set; }
    internal static SoundEvent Warn { get; private set; }

    internal static void Register()
    {
        Roar = MobVoice.Sound("hydra", "roar");
        Shoot = MobVoice.Sound("hydra", "shoot");
        ShootFire = MobVoice.Sound("hydra", "shoot_fire");
        Warn = MobVoice.Sound("hydra", "warn");
    }
}

using ConsolesForever.Sounds;

namespace ArcTwilightForest.Mobs.Bosses.Stronghold;

internal static class KnightSounds
{
    internal static SoundEvent Axe { get; private set; }
    internal static SoundEvent Pickaxe { get; private set; }

    internal static void Register()
    {
        Axe = MobVoice.Sound("knight_phantom", "axe");
        Pickaxe = MobVoice.Sound("knight_phantom", "pickaxe");
    }
}

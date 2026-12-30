using ArcTwilightForest.Mobs.Mounts;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Mobs.Bosses.YetiLair;

internal static class YetiLairSounds
{
    private const float GripVolume = 4.0f;

    internal static SoundEvent Alert { get; private set; }
    internal static SoundEvent Ice { get; private set; }
    internal static SoundEvent Pant { get; private set; }
    internal static GripSounds Grip { get; private set; }

    internal static void Register()
    {
        Alert = MobVoice.Sound("alpha_yeti", "alert");
        Ice = MobVoice.Sound("alpha_yeti", "ice");
        Pant = MobVoice.Sound("alpha_yeti", "pant");
        Grip = new GripSounds
        {
            Grab = MobVoice.Sound("alpha_yeti", "grab"), Throw = MobVoice.Sound("alpha_yeti", "throw"),
            Volume = GripVolume, LowPitch = 0.75f, PitchSpread = 0.25f
        };
    }
}

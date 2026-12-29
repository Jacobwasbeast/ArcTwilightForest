using ConsolesForever.Sounds;

namespace ArcTwilightForest.Mobs;

internal sealed class MobVoice
{
    private const string Root = "entity.twilightforest.";

    internal SoundEvent Ambient { get; init; }
    internal SoundEvent Hurt { get; init; }
    internal SoundEvent Death { get; init; }
    internal SoundEvent Step { get; init; }
    internal float PitchShift { get; init; }

    internal static MobVoice Of(string mob, bool hasStep = false, float pitchShift = 0.0f) => new()
    {
        Ambient = Sound(mob, "ambient"), Hurt = Sound(mob, "hurt"), Death = Sound(mob, "death"),
        Step = hasStep ? Sound(mob, "step") : null, PitchShift = pitchShift
    };

    internal static MobVoice OfPlayer() => new()
    {
        Hurt = SoundEvents.HostileHurt, Death = SoundEvents.HostileDeath
    };

    internal static SoundEvent Sound(string mob, string name) => TwilightRegistry.AddSound(Root + mob + "." + name);
}

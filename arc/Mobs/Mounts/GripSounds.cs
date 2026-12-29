using ConsolesForever.Entities.Mobs;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Mobs.Mounts;

internal sealed class GripSounds
{
    internal SoundEvent Grab { get; init; }
    internal SoundEvent Throw { get; init; }
    internal float Volume { get; init; } = 1.0f;
    internal float LowPitch { get; init; }
    internal float PitchSpread { get; init; }

    internal void PlayGrab(Mob captor) => Play(captor, Grab);

    internal void PlayThrow(Mob captor) => Play(captor, Throw);

    private void Play(Mob captor, SoundEvent sound) =>
        captor.PlaySound(sound, Volume, LowPitch + captor.GetRandom().NextFloat() * PitchSpread);
}

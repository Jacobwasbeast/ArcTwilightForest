using ArcTwilightForest.Sounds;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Trophies;

internal readonly record struct TrophyCry(SoundEvent Sound, float Volume, float Pitch)
{
    private const float PitchSpread = 0.1f;

    internal void Play(Level level, BlockPos pos) => level.PlaySound(null, pos, Sound, SoundSource.Blocks, Volume,
        level.Random.NextFloat() * PitchSpread + Pitch, TwilightSounds.Range);
}

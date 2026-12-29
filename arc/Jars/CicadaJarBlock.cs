using System;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Jars;

public sealed class CicadaJarBlock : CritterJarBlock
{
    private const int SongOdds = 75;
    private const float NoteHeight = 0.4f;
    private const float NoteSpread = 0.2f;

    internal CicadaJarBlock(Block critter, Block defaultLid) : base(critter, defaultLid)
    {
    }

    public override void AnimateTick(BlockState state, Level level, BlockPos pos, Random random)
    {
        level.AddParticle(ParticleType.ParticleNote, pos.X + 0.5f + JarSparks.Spread(random, NoteSpread),
            pos.Y + NoteHeight + JarSparks.Spread(random, NoteSpread),
            pos.Z + 0.5f + JarSparks.Spread(random, NoteSpread), 0.0, 0.0, 0.0, Array.Empty<int>());
        if (random.NextInt(SongOdds) == 0)
            level.PlayLocalSound(pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5, TwilightSounds.CicadaSong, SoundSource.Blocks,
                1.0f, 1.0f, false, TwilightSounds.Range);
    }
}

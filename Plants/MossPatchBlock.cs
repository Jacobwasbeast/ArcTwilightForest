using System;
using ConsolesForever.Blocks.States;
using ConsolesForever.Levels;
using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Plants;

public sealed class MossPatchBlock : PatchBlock
{
    private const int SporeOdds = 10;
    private const float SporeHeight = 0.1f;

    internal MossPatchBlock()
    {
    }

    public override bool MayPlaceOn(Level level, BlockPos pos, BlockState state)
    {
        return ForestPlantBlock.HasSolidTop(level, pos);
    }

    public override void AnimateTick(BlockState state, Level level, BlockPos pos, Random random)
    {
        if (random.NextInt(SporeOdds) == 0)
            level.AddParticle(ParticleType.ParticleTownAura, pos.X + random.NextFloat(), pos.Y + SporeHeight,
                pos.Z + random.NextFloat(), 0.0, 0.0, 0.0, Array.Empty<int>());
    }
}

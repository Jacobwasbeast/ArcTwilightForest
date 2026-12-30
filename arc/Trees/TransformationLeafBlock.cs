using System;
using ArcTwilightForest.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Trees;

public sealed class TransformationLeafBlock : TwilightLeafBlock
{
    private const double Gap = 0.05;

    internal static ParticleType Rune { get; private set; }

    internal static void RegisterRune() => Rune = TwilightRegistry.AddParticle("leaf_rune");

    public override void AnimateTick(BlockState state, Level level, BlockPos pos, Random random)
    {
        if (ForestPlantBlock.HasSolidTop(level, pos.Below()))
            return;
        level.AddParticle(Rune, pos.X + random.NextDouble(), pos.Y - Gap, pos.Z + random.NextDouble(), 0.0, 0.0, 0.0,
            Array.Empty<int>());
    }
}

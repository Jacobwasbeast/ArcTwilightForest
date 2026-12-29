using System;
using ArcTwilightForest.Critters;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Jars;

internal static class JarSparks
{
    private const float Middle = 0.4f;
    private const float Width = 0.2f;
    private const float Height = 0.3f;

    internal static void Show(Level level, BlockPos pos, Random random)
    {
        level.AddParticle(TwilightCritters.Spark, pos.X + 0.5f + Spread(random, Width),
            pos.Y + Middle + Spread(random, Height), pos.Z + 0.5f + Spread(random, Width), 0.0, 0.0, 0.0,
            Array.Empty<int>());
    }

    internal static float Spread(Random random, float reach) => (random.NextFloat() - random.NextFloat()) * reach;
}

using System;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.MagicWood;

internal static class CoreSparks
{
    private const int OreSparks = 16;
    private const double OreSpread = 1.25;
    private const double SortedDrop = 1.5;
    private const double SortedSpread = 0.5;
    private const int TransformedSparks = 9;
    private const double TransformedRing = 2.0;
    private static readonly int[] s_none = Array.Empty<int>();

    internal static ParticleType Log { get; private set; }
    internal static ParticleType Sorted { get; private set; }
    internal static ParticleType Transformed { get; private set; }

    internal static void Register()
    {
        Log = TwilightRegistry.AddParticle("log_core_particle");
        Sorted = TwilightRegistry.AddParticle("sorting_particle");
        Transformed = TwilightRegistry.AddParticle("transformation_particle");
    }

    internal static void ShowTime(Level level, double x, double y, double z)
    {
        level.SendParticles(Log, x, y, z, 0, 0.953, 0.698, 0.0, 1.0, s_none);
    }

    internal static void ShowOre(Level level, BlockPos ore, Random random)
    {
        for (int i = 0; i < OreSparks; ++i)
        {
            level.SendParticles(Log, ore.X + 0.5 + Spread(random, OreSpread), ore.Y + 0.5 + Spread(random, OreSpread),
                ore.Z + 0.5 + Spread(random, OreSpread), 0, 0.8, 0.9, 0.2, 1.0, s_none);
        }
    }

    internal static void ShowSorted(Level level, Storage from, Storage to, Random random)
    {
        double x = from.X - to.X;
        double y = from.Y - to.Y;
        double z = from.Z - to.Z;
        double scale = 1.0 / Math.Sqrt(x * x + y * y + z * z);
        level.SendParticles(Sorted, to.X, to.Y, to.Z, 0, (x + Spread(random, SortedSpread)) * scale,
            (y - SortedDrop + Spread(random, SortedSpread)) * scale, (z + Spread(random, SortedSpread)) * scale, 1.0,
            s_none);
    }

    internal static void ShowTransformed(Level level, BlockPos changed, Random random)
    {
        for (int i = 0; i < TransformedSparks; ++i)
        {
            double angle = random.NextFloat() * Math.Tau;
            double x = Math.Cos(angle) * TransformedRing;
            double z = Math.Sin(angle) * TransformedRing;
            level.SendParticles(Transformed, changed.X + 0.5 + x, changed.Y + 0.5, changed.Z + 0.5 + z, 0, -x, 0.0, -z,
                1.0, s_none);
        }
    }

    private static double Spread(Random random, double width) => (random.NextDouble() - 0.5) * width;
}

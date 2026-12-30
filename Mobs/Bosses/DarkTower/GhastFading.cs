using System;
using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Mobs.Bosses.DarkTower;

internal static class GhastFading
{
    internal const int Duration = 90;
    internal const int Burst = Duration / 3;
    private const int Clouds = 12;
    private const float CloudWidth = 1.8f;
    private const double CloudDrift = 0.02;
    private const int Threads = 40;
    private const double ThreadSpread = 0.05;

    internal static void Show(UrGhast ghast)
    {
        if (ghast.DeathTime <= Burst)
            BlowUp(ghast);
        else
            DrawTrail(ghast, ghast.DeathTime - Burst + 1);
    }

    private static void BlowUp(UrGhast ghast)
    {
        Random random = ghast.GetRandom();
        for (int i = 0; i < Clouds; ++i)
            ghast.Level.AddParticle(PickCloud(random),
                ghast.X + random.NextFloat() * ghast.BbWidth * CloudWidth - ghast.BbWidth,
                ghast.Y + random.NextFloat() * ghast.BbHeight,
                ghast.Z + random.NextFloat() * ghast.BbWidth * CloudWidth - ghast.BbWidth,
                random.NextGaussian() * CloudDrift, random.NextGaussian() * CloudDrift,
                random.NextGaussian() * CloudDrift, Array.Empty<int>());
    }

    private static ParticleType PickCloud(Random random)
    {
        if (random.NextBoolean())
            return ParticleType.ParticleRedDust;
        return random.NextBoolean() ? ParticleType.ParticleExplode : ParticleType.ParticleLargeExplode;
    }

    private static void DrawTrail(UrGhast ghast, int age)
    {
        BlockPos chest = ghast.ChestSpot;
        double share = age / (double)(Duration - Burst);
        double middle = ghast.Y + ghast.BbHeight / 2.0;
        double x = ghast.X + (chest.X + 0.5 - ghast.X) * share + Math.Sin(age * Math.PI * 0.1);
        double y = middle + (chest.Y + 0.5 - middle) * share + Math.Sin(age * Math.PI * 0.05);
        double z = ghast.Z + (chest.Z + 0.5 - ghast.Z) * share + Math.Cos(age * Math.PI * 0.1125);
        Random random = ghast.GetRandom();
        for (int i = 0; i < Threads; ++i)
        {
            double spread = ThreadSpread * i;
            ghast.Level.AddParticle(ParticleType.ParticleRedDust, x + (random.NextDouble() - 0.5) * spread,
                y + (random.NextDouble() - 0.5) * spread, z + (random.NextDouble() - 0.5) * spread, 0.0, 0.0, 0.0,
                Array.Empty<int>());
        }
    }
}

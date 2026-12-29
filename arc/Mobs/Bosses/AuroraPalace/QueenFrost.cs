using System;
using ArcTwilightForest.Frost;
using ArcTwilightForest.Mobs.Monsters.Ice;
using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Mobs.Bosses.AuroraPalace;

internal static class QueenFrost
{
    private const int Flakes = 3;
    private const float FlakeWidth = 0.3f;
    private const float FlakeHeight = 0.5f;
    private const float WarningSpread = 0.5f;
    private const int BeamFlakes = 10;
    private const double BeamReach = 0.5;
    private const double BeamHeight = 1.7;
    private const double Stray = 0.0075;
    private const int DeathClouds = 5;
    private const double CloudDrift = 0.02;

    internal static void Show(SnowQueen queen)
    {
        for (int i = 0; i < Flakes; ++i)
            Scatter(queen, IceMonsters.Flake, queen.Xo, queen.Yo + queen.GetEyeHeight(), queen.Zo, FlakeWidth,
                FlakeHeight);
        if (queen.Phase == QueenPhase.Drop)
            foreach (IceShield ice in queen.Ice)
                Scatter(queen, TwilightFrost.Warning, ice.Xo, ice.Yo, ice.Zo, WarningSpread, WarningSpread);
        if (queen.IsBreathing && queen.IsAlive())
            Breathe(queen);
    }

    internal static void Fade(SnowQueen queen)
    {
        Random random = queen.GetRandom();
        for (int i = 0; i < DeathClouds; ++i)
            queen.Level.AddParticle(
                random.NextBoolean() ? ParticleType.ParticleLargeExplode : ParticleType.ParticleExplode,
                queen.X + (random.NextFloat() * 2.0f - 1.0f) * queen.BbWidth,
                queen.Y + random.NextFloat() * queen.BbHeight,
                queen.Z + (random.NextFloat() * 2.0f - 1.0f) * queen.BbWidth, random.NextGaussian() * CloudDrift,
                random.NextGaussian() * CloudDrift, random.NextGaussian() * CloudDrift, Array.Empty<int>());
    }

    private static void Breathe(SnowQueen queen)
    {
        Random random = queen.GetRandom();
        Vec3 look = queen.GetLookAngle();
        for (int i = 0; i < BeamFlakes; ++i)
        {
            double spread = (2.0 + random.NextDouble() * 2.5) * Stray;
            double speed = 2.0 + random.NextDouble() * 0.15;
            queen.Level.AddParticle(TwilightQueen.Beam, queen.X + look.X * BeamReach,
                queen.Y + BeamHeight + look.Y * BeamReach, queen.Z + look.Z * BeamReach,
                (look.X + random.NextGaussian() * spread) * speed, random.NextGaussian() * spread * speed,
                (look.Z + random.NextGaussian() * spread) * speed, Array.Empty<int>());
        }
    }

    private static void Scatter(SnowQueen queen, ParticleType particle, double x, double y, double z, float width,
        float height)
    {
        Random random = queen.GetRandom();
        queen.Level.AddParticle(particle, x + (random.NextFloat() - random.NextFloat()) * width,
            y + (random.NextFloat() - random.NextFloat()) * height,
            z + (random.NextFloat() - random.NextFloat()) * width, 0.0, 0.0, 0.0, Array.Empty<int>());
    }
}

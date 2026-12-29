using System;
using ArcTwilightForest.Geometry;
using ArcTwilightForest.Jets;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Mobs.Bosses.HydraLair;

internal static class HeadSparks
{
    private const double MouthReach = 3.5;
    private const int Flames = 5;
    private const double FlameSpread = 0.0075;

    internal static Vector3d GetLips(HydraHead head) => head.Aim.Mouth + head.Aim.Direction * MouthReach;

    internal static void Show(HydraHead head)
    {
        switch (head.State)
        {
            case HeadState.FlameBeginning:
                Drift(head, ParticleType.ParticleFlame);
                Drift(head, ParticleType.ParticleSmoke);
                break;
            case HeadState.Flaming:
                Breathe(head);
                break;
            case HeadState.BiteBeginning:
            case HeadState.BiteReady:
                Drift(head, ParticleType.ParticleSplash);
                break;
            case HeadState.MortarBeginning:
                Drift(head, ParticleType.ParticleLargeSmoke);
                break;
        }
    }

    private static void Drift(HydraHead head, ParticleType particle)
    {
        Vector3d lips = GetLips(head);
        Level level = head.Skull.Level;
        Random random = level.Random;
        level.AddParticle(particle, lips.X + random.NextDouble() - 0.5, lips.Y + random.NextDouble() - 0.5,
            lips.Z + random.NextDouble() - 0.5, 0.0, 0.0, 0.0, Array.Empty<int>());
    }

    private static void Breathe(HydraHead head)
    {
        Vector3d lips = GetLips(head);
        Vector3d look = head.Aim.Direction;
        Level level = head.Skull.Level;
        Random random = level.Random;
        for (int i = 0; i < Flames; ++i)
        {
            double spread = (5.0 + random.NextDouble() * 2.5) * FlameSpread;
            var way = new Vector3d(random.NextGaussian(), random.NextGaussian(), random.NextGaussian());
            Vector3d speed = (look + way * spread) * (1.0 + random.NextDouble());
            level.AddParticle(JetSparks.LargeFlame, lips.X, lips.Y, lips.Z, speed.X, speed.Y, speed.Z,
                Array.Empty<int>());
        }
    }
}

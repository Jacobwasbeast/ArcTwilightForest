using System;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Clouds;

internal static class CloudPuffs
{
    private const int FewestLanding = 8;
    private const int MostLanding = 40;
    private const double Lift = 0.1;
    private const double WalkRise = 0.015;
    private const double WalkDrift = -0.5;
    private const double LandSpread = 2.5;
    private const double LandDrift = 0.0035;
    private const double LandRise = 0.0005;
    private static readonly int[] s_none = Array.Empty<int>();

    internal static ParticleType Puff { get; private set; }

    internal static void Register() => Puff = TwilightRegistry.AddParticle("cloud_puff");

    internal static void Walk(Level level, BlockPos pos, Entity entity)
    {
        Random random = level.Random;
        double x = Math.Clamp(entity.X + (random.NextDouble() - 0.5) * entity.BbWidth, pos.X, pos.X + 1.0);
        double z = Math.Clamp(entity.Z + (random.NextDouble() - 0.5) * entity.BbWidth, pos.Z, pos.Z + 1.0);
        level.AddParticle(Puff, x, entity.Y + Lift, z, entity.Xd * WalkDrift, WalkRise, entity.Zd * WalkDrift, s_none);
    }

    internal static void Land(Level level, Entity entity, float fallDistance)
    {
        Random random = level.Random;
        int count = Math.Clamp((int)fallDistance * 2, FewestLanding, MostLanding);
        for (int i = 0; i < count; ++i)
        {
            double x = (random.NextDouble() - 0.5) * entity.BbWidth * LandSpread;
            double z = (random.NextDouble() - 0.5) * entity.BbWidth * LandSpread;
            level.SendParticles(Puff, entity.X + x, entity.Y + Lift, entity.Z + z, 0, x * LandDrift * count,
                LandRise * count, z * LandDrift * count, 1.0, s_none);
        }
    }
}

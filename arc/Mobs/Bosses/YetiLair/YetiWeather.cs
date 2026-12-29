using System;
using ArcTwilightForest.Frost;
using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Mobs.Bosses.YetiLair;

internal static class YetiWeather
{
    private const int Flakes = 20;
    private const float FlakeStep = 50.0f;
    private const float BlizzardRadius = 3.0f;
    private const float BlizzardHeight = 5.0f;
    private const float SpinTicks = 10.0f;

    internal static void ShowBlizzard(AlphaYeti yeti)
    {
        float turn = yeti.TickCount / SpinTicks;
        for (int i = 0; i < Flakes; ++i)
        {
            double angle = turn + i * FlakeStep;
            yeti.Level.AddParticle(TwilightFrost.Snow, yeti.XOld + BlizzardRadius * Math.Cos(angle),
                yeti.YOld + (i + turn) % BlizzardHeight, yeti.ZOld + BlizzardRadius * Math.Sin(angle), 0.0, 0.0, 0.0,
                Array.Empty<int>());
        }
    }

    internal static void ShowSweat(AlphaYeti yeti)
    {
        Random random = yeti.GetRandom();
        double spread = yeti.BbWidth * 0.5;
        for (int i = 0; i < Flakes; ++i)
            yeti.Level.AddParticle(ParticleType.ParticleSplash, yeti.X + (random.NextDouble() - 0.5) * spread,
                yeti.Y + yeti.GetEyeHeight(), yeti.Z + (random.NextDouble() - 0.5) * spread,
                (random.NextFloat() - 0.5f) * 0.75f, 0.0, (random.NextFloat() - 0.5f) * 0.75f, Array.Empty<int>());
    }
}

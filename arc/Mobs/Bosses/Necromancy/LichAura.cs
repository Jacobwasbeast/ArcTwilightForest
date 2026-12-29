using System;
using ArcTwilightForest.Scepters;
using ArcTwilightForest.Trophies;
using ConsolesForever.Util.Math;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Mobs.Bosses.Necromancy;

internal static class LichAura
{
    private const double Reach = 0.65;
    private const double Height = 0.94;
    private const double Spread = 0.025;
    private const double Drift = 0.02;
    private const int MostDust = 8;

    private static readonly int s_bolt = MagicDust.Pack(0.36f, 0.96f, 0.86f);
    private static readonly int s_bomb = MagicDust.Pack(0.96f, 0.45f, 0.0f);

    internal static void Draw(Lich lich)
    {
        Random random = lich.GetRandom();
        if (lich.Phase == LichPhase.Melee)
        {
            double width = 2.0 * Reach * lich.BbWidth;
            lich.Level.AddParticle(TwilightTrophies.Anger, lich.X + (random.NextDouble() - 0.5) * width,
                lich.Y + lich.GetEyeHeight() + 0.25 + random.NextFloat() * 0.5,
                lich.Z + (random.NextDouble() - 0.5) * width, random.NextGaussian() * Drift,
                random.NextGaussian() * Drift, random.NextGaussian() * Drift, Array.Empty<int>());
            return;
        }

        float yaw = lich.YBodyRot * Mth.DegToRad;
        double x = lich.X + Mth.Cos(yaw) * Reach;
        double y = lich.Y + lich.BbHeight * Height;
        double z = lich.Z + Mth.Sin(yaw) * Reach;
        for (int i = random.NextInt(MostDust); i > 0; --i)
            MagicDust.Add(lich.Level, x + random.NextGaussian() * Spread, y + random.NextGaussian() * Spread,
                z + random.NextGaussian() * Spread, lich.IsBombNext ? s_bomb : s_bolt);
    }
}

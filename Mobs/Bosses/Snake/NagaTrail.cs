using System;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs.Bosses.Snake;

internal static class NagaTrail
{
    internal const int Ticks = 100;
    private const int Tail = 4;
    private const int Steps = 4;
    private const double Lift = 0.15;

    internal static void Draw(Naga naga, int elapsed)
    {
        BlockPos chest = naga.ChestSpot;
        double startY = naga.Y + naga.BbHeight * 0.5;
        double dx = chest.X + 0.5 - naga.X;
        double dy = chest.Y + 0.5 - startY;
        double dz = chest.Z + 0.5 - naga.Z;
        double angle = Math.Atan2(dz, dx) * Mth.RadToDeg + 180.0;
        double swayX = GetSway(angle);
        double swayZ = GetSway(angle + 90.0);
        for (int step = Steps; step < (Tail + 1) * Steps; ++step)
        {
            double time = elapsed - (double)step / Steps;
            if (time < 0.0)
                continue;
            double way = time / Ticks;
            Drop(naga.Level, naga.X + dx * way + Math.Sin(time * Math.PI * 0.075) * swayX,
                startY + dy * way + Math.Sin(time * Math.PI * 0.025) * 0.1,
                naga.Z + dz * way + Math.Cos(time * Math.PI * 0.0625) * swayZ);
        }
    }

    private static double GetSway(double angle)
    {
        double turn = angle % 180.0;
        return Math.Pow(Math.Min(turn, 180.0 - turn) / 90.0, 1.5) * 2.0;
    }

    private static void Drop(Level level, double x, double y, double z)
    {
        HitResult ground = level.Clip(Vec3.NewTemp(x, y + 2.0, z), Vec3.NewTemp(x, y - 3.0, z));
        level.AddParticle(ParticleType.ParticleComposter, x, (ground?.Location.Y ?? y - 3.0) + Lift, z, 0.0, 0.0, 0.0,
            Array.Empty<int>());
    }
}

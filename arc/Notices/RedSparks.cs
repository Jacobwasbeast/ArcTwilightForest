using System;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Notices;

internal static class RedSparks
{
    private const double Middle = 0.5;
    private const double Clearance = 0.5625;
    private static readonly int[] s_none = Array.Empty<int>();

    internal static void Show(Level level, double x, double y, double z)
    {
        level.AddParticle(ParticleType.ParticleRedDust, x, y, z, 0.0, 0.0, 0.0, s_none);
    }

    internal static void Surround(Level level, BlockPos pos)
    {
        Random random = level.Random;
        foreach (Direction side in Direction.Values)
        {
            if (level.IsSolidRender(pos.Relative(side)))
                continue;
            Show(level, pos.X + Place(side.StepX, random), pos.Y + Place(side.StepY, random),
                pos.Z + Place(side.StepZ, random));
        }
    }

    private static double Place(int step, Random random)
    {
        return step == 0 ? random.NextFloat() : Middle + Clearance * step;
    }
}

using ArcTwilightForest.Notices;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Tower;

internal static class AntibuilderOutline
{
    private const int DrawChance = 10;
    private const int EdgesDrawn = 3;
    private const int EdgeCount = 12;
    private const int EdgesPerAxis = 4;
    private const int Sparks = 16;
    private const double Jitter = 0.005;
    private const double Size = AntibuilderBlockEntity.Radius * 2 + 1;

    internal static void Draw(Level level, BlockPos pos)
    {
        Random random = level.Random;
        RedSparks.Show(level, pos.X + random.NextFloat(), pos.Y + random.NextFloat(), pos.Z + random.NextFloat());
        if (random.NextInt(DrawChance) != 0)
            return;
        var corner = new Vec3(pos.X - AntibuilderBlockEntity.Radius, pos.Y - AntibuilderBlockEntity.Radius,
            pos.Z - AntibuilderBlockEntity.Radius);
        var middle = new Vec3(pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5);
        for (int i = 0; i < EdgesDrawn; ++i)
        {
            int edge = random.NextInt(EdgeCount);
            Vec3 start = GetEnd(corner, edge, 0.0);
            Vec3 end = GetEnd(corner, edge, Size);
            DrawLine(level, start, end, random);
            DrawLine(level, random.NextBoolean() ? start : end, middle, random);
        }
    }

    private static Vec3 GetEnd(Vec3 corner, int edge, double along)
    {
        double first = (edge & 1) == 0 ? 0.0 : Size;
        double second = (edge & 2) == 0 ? 0.0 : Size;
        return (edge / EdgesPerAxis) switch
        {
            0 => new Vec3(corner.X + along, corner.Y + first, corner.Z + second),
            1 => new Vec3(corner.X + first, corner.Y + along, corner.Z + second),
            _ => new Vec3(corner.X + first, corner.Y + second, corner.Z + along)
        };
    }

    private static void DrawLine(Level level, Vec3 from, Vec3 to, Random random)
    {
        for (int i = 0; i < Sparks; ++i)
        {
            double part = i / (Sparks - 1.0);
            RedSparks.Show(level, from.X + (to.X - from.X) * part + random.NextFloat() * Jitter,
                from.Y + (to.Y - from.Y) * part + random.NextFloat() * Jitter,
                from.Z + (to.Z - from.Z) * part + random.NextFloat() * Jitter);
        }
    }
}

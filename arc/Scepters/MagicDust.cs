using System;
using ConsolesForever.Levels;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Scepters;

internal static class MagicDust
{
    private const int ByteBits = 8;
    private const int ByteMask = 0xFF;

    [ThreadStatic]
    private static int[] t_colour;

    internal static int Shade(Random random, float red, float green, float blue) =>
        Pack(Dim(random) * red, Dim(random) * green, Dim(random) * blue);

    internal static int Pack(float red, float green, float blue) =>
        (int)(red * ByteMask) << 2 * ByteBits | (int)(green * ByteMask) << ByteBits | (int)(blue * ByteMask);

    internal static float GetRed(int colour) => (float)(colour >> 2 * ByteBits & ByteMask) / ByteMask;

    internal static float GetGreen(int colour) => (float)(colour >> ByteBits & ByteMask) / ByteMask;

    internal static float GetBlue(int colour) => (float)(colour & ByteMask) / ByteMask;

    internal static void Add(Level level, double x, double y, double z, int colour)
    {
        t_colour ??= new int[1];
        t_colour[0] = colour;
        level.AddParticle(TwilightScepters.Dust, x, y, z, 0.0, 0.0, 0.0, t_colour);
    }

    private static float Dim(Random random) => random.NextFloat() * 0.5f + 0.5f;
}

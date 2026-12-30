using System;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Landmarks.AuroraPalaces;

internal static class IceWedge
{
    internal static int GetHeight(int x, int z) => Mth.Floor(Mth.Sqrt(x * x + z * z) + 0.5f);

    internal static void Build(PieceCanvas canvas, int size, int start, int step)
    {
        for (int x = 0; x < size; ++x)
        for (int z = 0; z < size; ++z)
        {
            int height = GetHeight(x, z);
            if (height == 0)
                continue;
            int end = start + step * (height - 1);
            canvas.Fill(PalaceBlocks.Wall, x, Math.Min(start, end), z, x, Math.Max(start, end), z);
        }
    }
}

using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Entities.Decoration;
using ConsolesForever.Util.Math;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks;

internal static class WallPaintings
{
    private const int Pixels = 16;

    internal static void Hang(PieceCanvas canvas, BlockPos pos, Direction facing, int width, int height, int tries)
    {
        Random random = canvas.Random;
        foreach (PaintingMotive motive in FindFitting(width, height, random))
        {
            int area = motive.Width * motive.Height / (Pixels * Pixels);
            if (random.NextInt(width * height) > area)
                continue;
            var painting = new Painting(canvas.Level, pos, facing, motive.Name);
            if (painting.Survives())
            {
                canvas.Level.AddEntity(painting);
                return;
            }

            if (tries-- <= 0)
                return;
        }
    }

    internal static void HangExact(PieceCanvas canvas, BlockPos pos, Direction facing, int width, int height)
    {
        List<PaintingMotive> fitting = FindFitting(width, height, canvas.Random);
        PaintingMotive motive = fitting.Find(other => other.Width == width * Pixels && other.Height == height * Pixels);
        if (motive == null)
            return;
        var painting = new Painting(canvas.Level, pos, facing, motive.Name);
        if (painting.Survives())
            canvas.Level.AddEntity(painting);
    }

    private static List<PaintingMotive> FindFitting(int width, int height, Random random)
    {
        var fitting = new List<PaintingMotive>();
        foreach (PaintingMotive motive in PaintingLocal.Motives)
        {
            if (motive.Width <= width * Pixels && motive.Height <= height * Pixels)
                fitting.Add(motive);
        }

        Mth.Shuffle(fitting, random);
        return fitting;
    }
}

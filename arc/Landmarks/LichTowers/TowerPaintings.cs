using System.Collections.Generic;
using System.Globalization;
using ConsolesForever.Core;
using ConsolesForever.Entities.Decoration;
using ConsolesForever.Util.Math;
using Random = ConsolesForever.Util.Math.Random;
namespace ArcTwilightForest.Landmarks.LichTowers;

internal static class TowerPaintings
{
    private const char Separator = ':';
    private const int Parts = 3;
    private const int Pixels = 16;

    internal static void Hang(PieceCanvas canvas, string marker, BlockPos pos, Rotation rotation, int tries, int odds)
    {
        Random random = canvas.Random;
        if (random.NextInt(odds) != 0)
            return;
        string[] parts = marker.Split(Separator);
        if (parts.Length != Parts || Direction.ByName(parts[0]) is not { } wall)
            return;
        int width = int.Parse(parts[1], CultureInfo.InvariantCulture);
        int height = int.Parse(parts[2], CultureInfo.InvariantCulture);
        Direction facing = rotation.Rotate(wall);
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

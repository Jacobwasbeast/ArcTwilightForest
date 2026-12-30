using System.Globalization;
using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.LichTowers;

internal static class TowerPaintings
{
    private const char Separator = ':';
    private const int Parts = 3;

    internal static void Hang(PieceCanvas canvas, string marker, BlockPos pos, Rotation rotation, int tries, int odds)
    {
        if (canvas.Random.NextInt(odds) != 0)
            return;
        string[] parts = marker.Split(Separator);
        if (parts.Length != Parts || Direction.ByName(parts[0]) is not { } wall)
            return;
        int width = int.Parse(parts[1], CultureInfo.InvariantCulture);
        int height = int.Parse(parts[2], CultureInfo.InvariantCulture);
        WallPaintings.Hang(canvas, pos, rotation.Rotate(wall), width, height, tries);
    }
}

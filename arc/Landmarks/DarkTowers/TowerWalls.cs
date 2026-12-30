using System;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.DarkTowers;

internal static class TowerWalls
{
    internal static void Build(PieceCanvas canvas, int size, int height)
    {
        int last = size - 1;
        BoundingBox part = canvas.Reach;
        for (int y = 0; y < height; ++y)
        for (int x = Math.Max(0, part.X0); x <= Math.Min(last, part.X1); ++x)
        for (int z = Math.Max(0, part.Z0); z <= Math.Min(last, part.Z1); ++z)
            canvas.Set(Pick(canvas, Math.Min(x, last - x), Math.Min(y, height - 1 - y), Math.Min(z, last - z)),
                x, y, z);
    }

    internal static void BuildFoundation(PieceCanvas canvas, int size) =>
        canvas.Fill(TowerBlocks.Encased, 0, -1, 0, size - 1, -1, size - 1);

    private static BlockState Pick(PieceCanvas canvas, int x, int y, int z)
    {
        int sides = (x == 0 ? 1 : 0) + (y == 0 ? 1 : 0) + (z == 0 ? 1 : 0);
        if (sides == 0)
            return TowerBlocks.Air;
        bool isCornerNotch = x <= 1 && y <= 1 && z <= 1;
        return sides > 1 || isCornerNotch ? TowerBlocks.Encased : TowerBlocks.PickWall(canvas.Random);
    }
}

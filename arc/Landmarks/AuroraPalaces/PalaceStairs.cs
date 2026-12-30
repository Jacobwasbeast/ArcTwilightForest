using System;
using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.AuroraPalaces;

internal sealed class PalaceStairs : TowerPiece
{
    private const int Length = 5;

    private readonly int _size;

    internal PalaceStairs(int depth, BlockPos corner, Direction facing, int size)
        : base(depth, Frame(corner.Above(1 - Length), facing, size, Length), facing) => _size = size;

    internal override void Build(PieceCanvas canvas)
    {
        int half = _size / 2;
        for (int x = 1; x < _size; ++x)
        {
            int y = Length - x;
            for (int z = -Math.Min(x, half); z <= Math.Min(x, half); ++z)
                BuildStep(canvas, x, y, Length + z);
            if (x > half)
                continue;
            for (int along = 0; along <= x; ++along)
            {
                BuildStep(canvas, along, y, Length - x);
                BuildStep(canvas, along, y, Length + x);
            }
        }

        canvas.Set(PalaceBlocks.Wall, 0, Length - 1, Length);
    }

    private static void BuildStep(PieceCanvas canvas, int x, int y, int z)
    {
        if (canvas.Get(x, y, z).GetMaterial().IsReplaceable())
            canvas.Fill(PalaceBlocks.Wall, x, y - 1, z, x, y, z);
    }
}

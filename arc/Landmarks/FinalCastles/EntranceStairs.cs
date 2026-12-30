using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal sealed class EntranceStairs : CastlePiece
{
    private const int Length = 12;
    private const int Middle = 6;

    internal EntranceStairs(int depth, BlockPos pos, Direction facing)
        : base(depth, Stretch(pos, facing, 0, -1, -Middle, Length, -1, Middle), facing)
    {
    }

    internal override void Build(PieceCanvas canvas)
    {
        for (int x = 1; x <= Length; ++x)
        {
            int y = 1 - x;
            Place(canvas, Direction.East, x, y, Middle);
            for (int side = 0; side <= x; ++side)
            {
                if (side is > 0 and <= Middle)
                {
                    Place(canvas, Direction.East, x, y, Middle - side);
                    Place(canvas, Direction.East, x, y, Middle + side);
                }

                if (x > Middle)
                    continue;
                Place(canvas, Direction.North, side, y, Middle - x);
                Place(canvas, Direction.South, side, y, Middle + x);
            }
        }

        canvas.FillDown(CastleBlocks.Brick, 0, 0, Middle);
    }

    private static void Place(PieceCanvas canvas, Direction facing, int x, int y, int z)
    {
        if (!canvas.Get(x, y, z).GetMaterial().IsReplaceable())
            return;
        canvas.Set(CastleBlocks.MakeStair(facing), x, y, z);
        canvas.FillDown(CastleBlocks.Brick, x, y - 1, z);
    }
}

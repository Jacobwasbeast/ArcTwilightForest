using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal static class TowerStairs
{
    private const int Steps = 4;
    private const int Headroom = 3;

    internal static void Build(PieceCanvas canvas, int y)
    {
        BlockState upper = CastleBlocks.MakeStair(Direction.West);
        BlockState lower = CastleBlocks.MakeStair(Direction.North);
        for (int i = 0; i < Steps; ++i)
        {
            canvas.Fill(upper, 8 - i, y - i, 8, 8 - i, y - i, 9);
            canvas.Fill(CastleBlocks.Brick, 8 - i, y - i - 1, 8, 8 - i, y - i - 1, 9);
            canvas.Clear(8 - i, y - i + 1, 8, 8 - i, y - i + Headroom, 9);
        }

        canvas.Fill(CastleBlocks.Brick, 3, y - Steps, 8, 4, y - Steps, 9);
        for (int i = 0; i < Steps; ++i)
        {
            int stepY = y - Steps - i;
            canvas.Fill(lower, 3, stepY, 7 - i, 4, stepY, 7 - i);
            canvas.Fill(CastleBlocks.Brick, 3, stepY - 1, 7 - i, 4, stepY - 1, 7 - i);
            canvas.Clear(3, stepY + 1, 7 - i, 4, stepY + Headroom, 7 - i);
        }
    }
}

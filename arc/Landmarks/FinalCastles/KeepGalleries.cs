using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal static class KeepGalleries
{
    private const int Steps = 5;
    private const int Headroom = 3;
    private const int UpperFloor = 30;
    private const int LowerFloor = 25;

    internal static void Build(PieceCanvas canvas)
    {
        canvas.Fill(CastleBlocks.PickWall, 13, UpperFloor, 1, 47, UpperFloor, 12);
        canvas.Fill(CastleBlocks.Fence, 13, UpperFloor + 1, 12, 36, UpperFloor + 1, 12);
        canvas.Fill(CastleBlocks.PickWall, 13, UpperFloor, 36, 47, UpperFloor, 47);
        canvas.Fill(CastleBlocks.Fence, 13, UpperFloor + 1, 36, 36, UpperFloor + 1, 36);
        canvas.Fill(CastleBlocks.PickWall, 1, UpperFloor, 1, 12, UpperFloor, 47);
        canvas.Fill(CastleBlocks.Fence, 12, UpperFloor + 1, 12, 12, UpperFloor + 1, 36);
        canvas.Fill(CastleBlocks.PickWall, 38, LowerFloor, 13, 47, LowerFloor, 35);
        for (int i = 0; i < Steps; ++i)
        {
            BuildTopStep(canvas, UpperFloor - i, 10 + i, Direction.South);
            BuildTopStep(canvas, UpperFloor - i, 38 - i, Direction.North);
            BuildLowStep(canvas, 37 - i, LowerFloor - i, 14);
            BuildLowStep(canvas, 37 - i, LowerFloor - i, 26);
        }
    }

    private static void BuildTopStep(PieceCanvas canvas, int y, int z, Direction facing)
    {
        canvas.Fill(CastleBlocks.MakeStair(facing), 38, y, z, 46, y, z);
        canvas.Fill(CastleBlocks.Brick, 38, y - 1, z, 46, y - 1, z);
        canvas.Clear(38, y + 1, z, 46, y + Headroom, z);
    }

    private static void BuildLowStep(PieceCanvas canvas, int x, int y, int z)
    {
        canvas.Fill(CastleBlocks.MakeStair(Direction.West), x, y, z, x, y, z + 8);
        canvas.Fill(CastleBlocks.Brick, x, y - 1, z, x, y - 1, z + 8);
    }
}

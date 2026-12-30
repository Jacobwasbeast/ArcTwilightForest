using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal sealed class PeakedRoof : CastlePiece
{
    private const int Rise = 18;
    private const int Last = 16;

    internal PeakedRoof(int depth, BoundingBox tower, Direction facing) : base(depth, Crown(tower, Rise), facing)
    {
    }

    internal override void Build(PieceCanvas canvas)
    {
        for (int i = 0; i < 3; ++i)
        {
            canvas.Fill(CastleBlocks.RoofTile, 1, i, i, 15, i, i);
            canvas.Fill(CastleBlocks.RoofTile, 1, i, Last - i, 15, i, Last - i);
            BuildSlope(canvas, 3 + i, 3 + i * 2, 4 + i * 2);
            BuildSlope(canvas, 6 + i, 9 + i * 3, 11 + i * 3);
        }

        BuildRidge(canvas);
        RoofParts.BuildCornice(canvas.Turn(Rotation.Clockwise90));
        RoofParts.BuildCornice(canvas.Turn(Rotation.Counterclockwise90));
        foreach (Rotation rotation in Rotation.Values)
            RoofParts.BuildCorner(canvas.Turn(rotation), 2);
    }

    private static void BuildSlope(PieceCanvas canvas, int z, int low, int high)
    {
        foreach (bool isFar in new[] { false, true })
        {
            int row = isFar ? Last - z : z;
            int outer = isFar ? row : row - 1;
            canvas.Fill(CastleBlocks.RoofTile, 2, low, row, 14, high, row);
            foreach (int x in new[] { 1, 15 })
            {
                canvas.Fill(CastleBlocks.RoofTile, x, 1, row, x, low, row);
                canvas.Fill(CastleBlocks.Brick, x, low, outer, x, high, outer + 1);
            }
        }
    }

    private static void BuildRidge(PieceCanvas canvas)
    {
        canvas.Fill(CastleBlocks.RoofTile, 1, Rise, 8, 5, Rise, 8);
        canvas.Fill(CastleBlocks.RoofTile, 11, Rise, 8, 14, Rise, 8);
        canvas.Fill(CastleBlocks.RoofTile, 0, Rise - 1, 8, 1, Rise + 1, 8);
        canvas.Fill(CastleBlocks.RoofTile, 15, Rise - 1, 8, 16, Rise + 1, 8);
    }
}

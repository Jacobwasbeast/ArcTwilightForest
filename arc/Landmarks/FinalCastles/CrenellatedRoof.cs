using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal sealed class CrenellatedRoof : CastlePiece
{
    private const int Rise = 5;

    private readonly int _last;

    internal CrenellatedRoof(int depth, BoundingBox tower, Direction facing)
        : base(depth, Crown(tower, Rise), facing) => _last = Box.X1 - Box.X0;

    internal override void Build(PieceCanvas canvas)
    {
        foreach (Rotation rotation in Rotation.Values)
        {
            PieceCanvas side = canvas.Turn(rotation);
            RoofParts.BuildCorner(side, 3);
            side.Fill(CastleBlocks.Brick, 4, 0, 1, _last - 4, 1, 1);
            for (int x = 5; x < _last - 5; x += 4)
            {
                side.Fill(CastleBlocks.Brick, x, 0, 0, x + 2, 3, 2);
                side.Fill(CastleBlocks.Brick, x + 1, -2, 1, x + 1, -1, 1);
            }
        }
    }
}

using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal sealed class SmallCrown : CastlePiece
{
    private const int Rise = 5;

    internal SmallCrown(int depth, BoundingBox tower, Direction facing) : base(depth, Crown(tower, Rise), facing)
    {
    }

    internal override void Build(PieceCanvas canvas)
    {
        foreach (Rotation rotation in Rotation.Values)
        {
            PieceCanvas side = canvas.Turn(rotation);
            side.Fill(CastleBlocks.Brick, 0, -1, 0, 2, 3, 2);
            RoofParts.BuildCorbel(side);
            side.Fill(CastleBlocks.Brick, 3, 0, 1, 9, 1, 1);
            side.Fill(CastleBlocks.Brick, 4, 0, 0, 5, 3, 2);
            side.Fill(CastleBlocks.Brick, 7, 0, 0, 8, 3, 2);
        }
    }
}

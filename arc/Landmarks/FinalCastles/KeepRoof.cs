using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal sealed class KeepRoof : CastlePiece
{
    private const int Rise = 5;

    internal KeepRoof(int depth, BoundingBox keep, Direction facing) : base(depth, Crown(keep, Rise), facing)
    {
    }

    internal override void Build(PieceCanvas canvas)
    {
        canvas.Fill(CastleColour.Violet.Runes, 2, 2, 2, 50, 2, 50);
        foreach (Rotation rotation in Rotation.Values)
        {
            PieceCanvas side = canvas.Turn(rotation);
            side.Fill(CastleBlocks.Brick, 3, 1, 1, 45, 3, 1);
            for (int x = 10; x < 41; x += 5)
            {
                side.Fill(CastleBlocks.Brick, x, 1, 0, x + 2, 5, 2);
                side.Set(CastleBlocks.Brick, x + 1, 0, 1);
            }
        }
    }
}

using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal sealed class BellFooting : CastlePiece
{
    private const int Middle = -16;
    private const int Low = -32;

    private readonly int _last;

    internal BellFooting(int depth, BoundingBox tower, Direction facing)
        : base(depth, Skirt(tower, tower.Y1 - 1, 2), facing) => _last = Box.X1 - Box.X0;

    internal override void Build(PieceCanvas canvas)
    {
        foreach (Rotation rotation in Rotation.Values)
        {
            PieceCanvas side = canvas.Turn(rotation);
            BuildCorner(side);
            for (int x = 6; x < _last - 3; x += 4)
            {
                side.FillDown(CastleBlocks.Brick, x, -1, 1);
                side.FillDown(CastleBlocks.Brick, x, Middle, 0);
            }
        }
    }

    private static void BuildCorner(PieceCanvas side)
    {
        side.FillDown(CastleBlocks.Brick, 2, -1, 1);
        side.FillDown(CastleBlocks.Brick, 1, -1, 2);
        side.FillDown(CastleBlocks.Brick, 2, Middle, 0);
        side.FillDown(CastleBlocks.Brick, 0, Middle, 2);
        for (int x = 0; x <= 1; ++x)
        for (int z = 0; z <= 1; ++z)
            side.FillDown(CastleBlocks.Brick, x, Low, z);
    }
}

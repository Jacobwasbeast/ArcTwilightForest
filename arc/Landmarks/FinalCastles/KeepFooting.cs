using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal sealed class KeepFooting : CastlePiece
{
    private const int Middle = -16;

    internal KeepFooting(int depth, BoundingBox keep, Direction facing) : base(depth, new BoundingBox(keep), facing)
    {
    }

    internal override void Build(PieceCanvas canvas)
    {
        for (int x = 4; x < 45; ++x)
        for (int z = 4; z < 45; ++z)
            canvas.FillDown(CastleBlocks.Brick, x, -1, z);
        foreach (Rotation rotation in Rotation.Values)
            BuildSide(canvas.Turn(rotation));
        PieceCanvas gate = canvas.Turn(Rotation.Clockwise90);
        for (int i = 0; i < 3; ++i)
        {
            gate.FillDown(CastleBlocks.Brick, 21, -2 - i * 2, i);
            gate.FillDown(CastleBlocks.Brick, 27, -2 - i * 2, i);
        }
    }

    private static void BuildSide(PieceCanvas side)
    {
        side.FillDown(CastleBlocks.Brick, 3, -2, 3);
        side.Fill(CastleBlocks.Brick, 2, -2, 1, 46, -1, 1);
        side.Fill(CastleBlocks.Brick, 2, -4, 2, 45, -1, 2);
        side.Fill(CastleBlocks.Brick, 4, -6, 3, 44, -1, 3);
        for (int x = 9; x < 45; x += 6)
            BuildPiling(side, x);
        BuildPiling(side, 4);
        BuildPiling(side, 44);
    }

    private static void BuildPiling(PieceCanvas side, int x)
    {
        side.FillDown(CastleBlocks.Brick, x, -7, 3);
        side.FillDown(CastleBlocks.Brick, x, Middle, 2);
        for (int i = 0; i < 3; ++i)
            side.Set(CastleBlocks.Brick, x, -1 - i * 2, i);
    }
}

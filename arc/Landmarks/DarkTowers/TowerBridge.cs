using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.DarkTowers;

internal sealed class TowerBridge : TowerPiece
{
    internal const int Width = 5;

    private static readonly BlockPos s_exit = new(Width - 1, 1, Width / 2);

    internal TowerBridge(int depth, BlockPos corner, Direction facing)
        : base(depth, Frame(corner, facing, Width, Width), facing)
    {
    }

    internal BlockPos FindNextCorner(int size) => FindCornerBehind(s_exit, size, Facing);

    internal override void Build(PieceCanvas canvas)
    {
        canvas.Fill(TowerBlocks.Towerwood, 0, 0, 0, 4, 4, 4);
        foreach (int y in new[] { 0, 4 })
        {
            canvas.Fill(TowerBlocks.Encased, 0, y, 0, 4, y, 0);
            canvas.Fill(TowerBlocks.Encased, 0, y, 4, 4, y, 4);
        }

        canvas.Clear(0, 1, 1, 4, 3, 3);
    }
}

using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.DarkTowers;

internal sealed class TowerBalcony : TowerPiece
{
    internal const int Width = 5;

    internal TowerBalcony(int depth, BlockPos corner, Direction facing)
        : base(depth, Frame(corner, facing, Width, Width), facing)
    {
    }

    internal override void Build(PieceCanvas canvas)
    {
        canvas.Fill(TowerBlocks.Encased, 0, 0, 0, 2, 0, 4);
        canvas.Fill(TowerBlocks.Towerwood, 0, 0, 1, 1, 0, 3);
        canvas.Fill(TowerBlocks.Fence, 0, 1, 0, 2, 1, 4);
        canvas.Set(TowerBlocks.Encased, 2, 1, 0);
        canvas.Set(TowerBlocks.Encased, 2, 1, 4);
        canvas.Clear(0, 1, 1, 1, 1, 3);
    }
}

using System;
using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.AuroraPalaces;

internal sealed class PalaceBridge : TowerPiece
{
    internal const int Width = 5;

    private const int SideRoom = 4;
    private const int Top = 6;
    private const int PillarStep = 3;

    private readonly int _length;

    internal PalaceBridge(int depth, BlockPos corner, Direction facing, int length)
        : base(depth, Measure(corner, facing, length), facing) => _length = length;

    internal override void Build(PieceCanvas canvas)
    {
        const int far = SideRoom + Width - 1;
        canvas.Clear(0, 1, 0, _length, Top - 1, SideRoom);
        canvas.Fill(PalaceBlocks.Wall, 0, 0, SideRoom, _length, 0, far);
        canvas.Fill(PalaceBlocks.Wall, 0, Top, SideRoom, _length, Top, far);
        for (int x = 2; x < _length; x += PillarStep)
        {
            canvas.Fill(PalaceBlocks.Pillar, x, 1, SideRoom, x, Top - 1, SideRoom);
            canvas.Fill(PalaceBlocks.Pillar, x, 1, far, x, Top - 1, far);
        }
    }

    private static BoundingBox Measure(BlockPos corner, Direction facing, int length)
    {
        const int far = Width;
        BlockPos near = corner.Relative(facing, -SideRoom);
        BlockPos end = corner.Relative(facing, far).Relative(facing.GetCounterClockWise(), length);
        return new BoundingBox(Math.Min(near.X, end.X), corner.Y, Math.Min(near.Z, end.Z),
            Math.Max(near.X, end.X), corner.Y + Top, Math.Max(near.Z, end.Z));
    }
}

using ConsolesForever.Core;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal sealed class CastleBridge : CastlePiece
{
    private const int HalfWidth = 3;
    private const int Rise = 4;
    private const float ArchTurn = 1.6f;

    private readonly int _last;

    internal CastleBridge(int depth, BlockPos pos, Direction facing, int length)
        : base(depth, Stretch(pos, facing, 0, -1, -HalfWidth, length - 1, Rise, HalfWidth), facing) =>
        _last = length - 1;

    internal override void Build(PieceCanvas canvas)
    {
        canvas.Fill(CastleBlocks.PickWall, 0, 0, 0, _last, 1, 6);
        foreach (int z in new[] { 0, 6 })
        {
            canvas.Fill(CastleBlocks.Beam, 0, 2, z, _last, 2, z);
            BuildArch(canvas, z);
        }

        BuildGate(canvas, 0);
        BuildGate(canvas, _last);
    }

    private void BuildArch(PieceCanvas canvas, int z)
    {
        int third = _last / 3;
        for (int i = 0; i < third; ++i)
        {
            int depth = third - (int)(Mth.Cos((third - i) / (float)third * ArchTurn) * third);
            canvas.Fill(CastleBlocks.PickWall, i, -depth, z, i, 0, z);
            canvas.Fill(CastleBlocks.PickWall, _last - i, -depth, z, _last - i, 0, z);
        }
    }

    private static void BuildGate(PieceCanvas canvas, int x)
    {
        canvas.Fill(CastleBlocks.Pillar, x, 2, 1, x, 7, 1);
        canvas.Fill(CastleBlocks.Pillar, x, 2, 5, x, 7, 5);
        canvas.Fill(CastleBlocks.Accent, x, 6, 2, x, 6, 4);
        canvas.Set(CastleBlocks.Pillar, x, 7, 3);
    }
}

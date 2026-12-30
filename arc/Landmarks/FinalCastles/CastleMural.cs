using ConsolesForever.Core;
using ConsolesForever.Util.Math;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal sealed class CastleMural : CastlePiece
{
    private readonly MuralPattern _pattern;

    internal CastleMural(int depth, BlockPos pos, Direction facing, int width, int height, Random random)
        : base(depth, Stretch(pos, facing, 0, -height / 2, -width / 2, 0, height - 1 - height / 2,
            width - 1 - width / 2), facing) =>
        _pattern = new MuralPattern(width, height, random);

    internal override void Build(PieceCanvas canvas)
    {
        for (int x = 0; x < _pattern.Width; ++x)
        for (int y = 0; y < _pattern.Height; ++y)
        {
            if (_pattern.IsDrawn(x, y))
                canvas.Set(CastleColour.Yellow.Runes, 0, y, x);
        }
    }
}

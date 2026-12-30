using ArcTwilightForest.Landmarks.Templates;
using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.LichTowers;

internal sealed class WingBridge : TowerPart
{
    private readonly bool _isCentral;

    internal WingBridge(JoinedTemplate join, bool isCentral) : base(join, PartRole.Fitting, TowerMasonry.Aged) =>
        _isCentral = isCentral;

    internal override void Build(PieceCanvas canvas)
    {
        base.Build(canvas);
        if (!_isCentral)
            return;
        BlockPos left = Join.Source.Pos.Relative(Join.Source.Front.GetClockWise());
        BlockPos right = Join.Source.Pos.Relative(Join.Source.Front.GetCounterClockWise());
        RemoveBanister(canvas, left);
        RemoveBanister(canvas, left.Above());
        RemoveBanister(canvas, right);
        RemoveBanister(canvas, right.Below());
    }
}

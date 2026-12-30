using ArcTwilightForest.Landmarks.Templates;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;
namespace ArcTwilightForest.Landmarks.LichTowers;

internal sealed class TowerSegment : TowerPart
{
    private const int PaintingTries = 2;
    private const int PaintingOdds = 10;

    internal TowerSegment(JoinedTemplate join, int depth, bool hasMobBridge, bool hasWings, bool isLast)
        : base(join, PartRole.Indoors, TowerMasonry.GetSegment(depth))
    {
        Depth = depth;
        HasMobBridge = hasMobBridge;
        HasWings = hasWings;
        IsLast = isLast;
    }

    internal int Depth { get; }
    internal bool HasMobBridge { get; }
    internal bool HasWings { get; }
    internal bool IsLast { get; }

    protected override void Furnish(PieceCanvas canvas, string marker, BlockPos pos)
    {
        canvas.Put(GameBlocks.Air.DefaultBlockState, pos);
        TowerPaintings.Hang(canvas, marker, pos, Rotation, PaintingTries, PaintingOdds);
    }
}

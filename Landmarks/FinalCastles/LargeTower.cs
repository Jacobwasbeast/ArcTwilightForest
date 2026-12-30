using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal sealed class LargeTower : CastlePiece
{
    private const int Radius = 6;
    private const int Length = 13;
    private const int Height = 61;

    internal LargeTower(int depth, BlockPos pos, Direction facing)
        : base(depth, Center(pos, Radius, Height - 1), facing)
    {
    }

    internal void Dress(LandmarkLayout layout)
    {
        layout.Add(new SmallCrown(Depth, Box, Facing));
        CastleFilling.Add(layout, "large_tower", "large_tower", Locate(0, 1, 2), Facing.GetCounterClockWise(),
            Direction.UP);
    }

    internal override void Build(PieceCanvas canvas)
    {
        CastleBlocks.BuildHall(canvas, 0, 0, 0, 12, 59, 12);
        KeepTowers.Decorate(canvas, MakeRandom(canvas.Level), CastleColour.Blue, Length, Height);
        canvas.Fill(CastleColour.Yellow.Door, 0, 1, 1, 0, 4, 3);
    }
}

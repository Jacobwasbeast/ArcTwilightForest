using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.DarkTowers;

internal static class Timbers
{
    internal static BlockState Lay(BlockState log, Direction along) =>
        log.SetValue(RotatedPillarBlock.RotatedPillarBlockAxisProperty, along.Axis);

    internal static void BuildPost(PieceCanvas canvas, BlockState log, int x, int y, int z, int spacing) =>
        canvas.Fill(Lay(log, Direction.UP), x, y - spacing + 1, z, x, y - 1, z);

    internal static void BuildLadder(PieceCanvas canvas, BlockState log, int x, int y, int z, Direction facing,
        int spacing)
    {
        BuildPost(canvas, log, x, y, z, spacing);
        int side = x - facing.StepX;
        canvas.Fill(Fittings.MakeLadder(facing), side, y - spacing + 1, z, side, y - 1, z);
    }
}

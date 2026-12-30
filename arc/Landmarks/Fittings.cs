using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Blocks.Redstone;
using ConsolesForever.Blocks.Redstone.Pistons;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Landmarks;

internal static class Fittings
{
    internal static BlockState MakeStair(Block stairs, Direction facing, bool isUpsideDown = false) =>
        stairs.DefaultBlockState.SetValue(StairBlock.Facing, facing)
            .SetValue(StairBlock.Half, isUpsideDown ? StairBlockHalf.Top : StairBlockHalf.Bottom);

    internal static BlockState MakeLadder(Direction facing) =>
        GameBlocks.Ladder.DefaultBlockState.SetValue(LadderBlock.Facing, facing);

    internal static BlockState MakeLever(LeverDirection direction, bool isPowered = false) =>
        GameBlocks.Lever.DefaultBlockState.SetValue(LeverBlock.Facing, direction)
            .SetValue(LeverBlock.Powered, isPowered);

    internal static BlockState MakePiston(PistonBaseBlock piston, Direction facing) =>
        piston.DefaultBlockState.SetValue(PistonBaseBlock.Facing, facing);
}

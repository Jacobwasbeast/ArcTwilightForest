using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Ironwork;

public sealed class IronLadderBlock : LadderBlock
{
    internal IronLadderBlock()
    {
        RegisterDefaultState(DefaultBlockState.SetValue(Left, false).SetValue(Right, false));
        SetClimbable();
    }

    internal static BooleanProperty Left { get; } = (BooleanProperty)BooleanProperty.Create("left");
    internal static BooleanProperty Right { get; } = (BooleanProperty)BooleanProperty.Create("right");

    public override BlockState FillVirtualBlockStateProperties(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        Direction facing = state.GetValue(Facing);
        return state.SetValue(Left, Continues(levelSource, pos.Relative(facing.GetCounterClockWise()), facing))
            .SetValue(Right, Continues(levelSource, pos.Relative(facing.GetClockWise()), facing));
    }

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Facing, Left, Right }, 3);
    }

    private bool Continues(LevelSource levelSource, BlockPos pos, Direction facing)
    {
        BlockState state = levelSource.GetBlockState(pos);
        return state.GetBlock() == this && state.GetValue(Facing) == facing;
    }
}

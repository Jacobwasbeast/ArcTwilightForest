using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Plants;

public class PatchBlock : Bush
{
    private const int NorthBit = 1;
    private const int EastBit = 2;
    private const int SouthBit = 4;
    private const int WestBit = 8;
    private const int SideCount = 4;
    private const int AllSides = 15;

    internal PatchBlock()
    {
        SetTicking(false);
        DerivedInit();
        RegisterDefaultState(GetBlockState(0));
    }

    internal static BooleanProperty North { get; } = (BooleanProperty)BooleanProperty.Create("north");
    internal static BooleanProperty East { get; } = (BooleanProperty)BooleanProperty.Create("east");
    internal static BooleanProperty South { get; } = (BooleanProperty)BooleanProperty.Create("south");
    internal static BooleanProperty West { get; } = (BooleanProperty)BooleanProperty.Create("west");

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        PatchShape shape = PatchShape.At(pos.X + levelSource.GetWorldOffsetX(), pos.Y,
            pos.Z + levelSource.GetWorldOffsetZ());
        return shape.ToBox(state.GetValue(North), state.GetValue(East), state.GetValue(South), state.GetValue(West));
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return Connect(level, pos);
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        base.NeighborChanged(state, level, pos, block, fromPos);
        BlockState connected = Connect(level, pos);
        if (connected != state)
            level.SetBlock(pos, connected, UpdateClients, false);
    }

    public override BlockState GetBlockState(int data)
    {
        return StateDefinition.Any().SetValue(North, (data & NorthBit) != 0).SetValue(East, (data & EastBit) != 0)
            .SetValue(South, (data & SouthBit) != 0).SetValue(West, (data & WestBit) != 0);
    }

    public override int ConvertBlockStateToLegacyData(BlockState state)
    {
        return (state.GetValue(North) ? NorthBit : 0) | (state.GetValue(East) ? EastBit : 0) |
               (state.GetValue(South) ? SouthBit : 0) | (state.GetValue(West) ? WestBit : 0);
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        if (rotation == Rotation.Clockwise90)
            return Turn(state, 1);
        if (rotation == Rotation.Clockwise180)
            return Turn(state, 2);
        return rotation == Rotation.Counterclockwise90 ? Turn(state, 3) : state;
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        if (mirror == ConsolesForever.Core.Mirror.LeftRight)
            return state.SetValue(North, state.GetValue(South)).SetValue(South, state.GetValue(North));
        if (mirror == ConsolesForever.Core.Mirror.FrontBack)
            return state.SetValue(East, state.GetValue(West)).SetValue(West, state.GetValue(East));
        return state;
    }

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { North, East, South, West }, SideCount);
    }

    private BlockState Connect(Level level, BlockPos pos)
    {
        return DefaultBlockState.SetValue(North, IsSame(level, pos.North()))
            .SetValue(East, IsSame(level, pos.East())).SetValue(South, IsSame(level, pos.South()))
            .SetValue(West, IsSame(level, pos.West()));
    }

    private bool IsSame(Level level, BlockPos pos) => level.GetBlockState(pos).GetBlock() == this;

    private BlockState Turn(BlockState state, int quarters)
    {
        int sides = ConvertBlockStateToLegacyData(state) << quarters;
        return GetBlockState((sides | sides >> SideCount) & AllSides);
    }
}

using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Building;

public sealed class LinedTerrorcottaBlock : Block
{
    internal LinedTerrorcottaBlock() : base(Material.Stone)
    {
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Rotated, false));
    }

    private static BooleanProperty Rotated { get; } = (BooleanProperty)BooleanProperty.Create("rotated");

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return DefaultBlockState.SetValue(Rotated, placer.GetDirection().Axis == DirectionAxis.Z);
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return rotation.Type is RotationType.Clockwise90 or RotationType.CounterClockwise90
            ? state.Cycle(Rotated)
            : state;
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        return mirror.Type == MirrorType.None ? state : state.Cycle(Rotated);
    }

    public override BlockState GetBlockState(int data) => DefaultBlockState.SetValue(Rotated, data != 0);

    public override int ConvertBlockStateToLegacyData(BlockState state) => state.GetValue(Rotated) ? 1 : 0;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Rotated }, 1);
    }
}

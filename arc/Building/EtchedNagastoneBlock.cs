using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Building;

public sealed class EtchedNagastoneBlock : DirectionalBlock
{
    internal EtchedNagastoneBlock() : base(Material.Stone)
    {
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(FacingProperty, Direction.Down));
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return DefaultBlockState.SetValue(FacingProperty, Direction.GetNearestLookingDirection(placer));
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return state.SetValue(FacingProperty, rotation.Rotate(state.GetValue(FacingProperty)));
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        return state.SetValue(FacingProperty, mirror.Apply(state.GetValue(FacingProperty)));
    }

    public override BlockState GetBlockState(int data)
    {
        return DefaultBlockState.SetValue(FacingProperty, Direction.From3DDataValue(data));
    }

    public override int ConvertBlockStateToLegacyData(BlockState state) => state.GetValue(FacingProperty).Data3D;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { FacingProperty }, 1);
    }
}

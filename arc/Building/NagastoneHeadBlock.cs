using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Building;

public sealed class NagastoneHeadBlock : HorizontalDirectionalBlock
{
    internal NagastoneHeadBlock() : base(Material.Stone)
    {
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(FacingProperty, Direction.North));
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return DefaultBlockState.SetValue(FacingProperty, placer.GetDirection().GetOpposite());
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
        return DefaultBlockState.SetValue(FacingProperty, Direction.From2DDataValue(data));
    }

    public override int ConvertBlockStateToLegacyData(BlockState state) => state.GetValue(FacingProperty).Data2D;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { FacingProperty }, 1);
    }
}

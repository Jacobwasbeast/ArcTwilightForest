using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Building;

public sealed class ReversiblePillarBlock : RotatedPillarBlock
{
    private const int ReversedBit = 1;

    internal ReversiblePillarBlock() : base(Material.Stone)
    {
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(RotatedPillarBlockAxisProperty, DirectionAxis.Y)
            .SetValue(Reversed, false));
    }

    internal static BooleanProperty Reversed { get; } = (BooleanProperty)BooleanProperty.Create("reversed");

    public override DirectionAxis GetAxis(BlockState state) => state.GetValue(RotatedPillarBlockAxisProperty);

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return base.GetStateForPlacement(level, pos, direction, hitX, hitY, hitZ, auxValue, placer)
            .SetValue(Reversed, direction.AxisDirection == AxisDirection.Negative);
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        DirectionAxis axis = GetAxis(state);
        bool flips = mirror.Type switch
        {
            MirrorType.LeftRight => axis != DirectionAxis.X,
            MirrorType.FrontBack => axis != DirectionAxis.Z,
            _ => false
        };
        return flips ? state.Cycle(Reversed) : state;
    }

    public override BlockState GetBlockState(int data)
    {
        return base.GetBlockState(data).SetValue(Reversed, (data & ReversedBit) != 0);
    }

    public override int ConvertBlockStateToLegacyData(BlockState state)
    {
        return base.ConvertBlockStateToLegacyData(state) | (state.GetValue(Reversed) ? ReversedBit : 0);
    }

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { RotatedPillarBlockAxisProperty, Reversed }, 2);
    }
}

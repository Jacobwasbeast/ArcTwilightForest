using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Building;

public sealed class SpiralBrickBlock : Block
{
    private const int CornerMask = 3;
    private const int XBit = 4;
    private const int ZBit = 8;
    private const float Middle = 0.5f;

    internal SpiralBrickBlock() : base(Material.Stone)
    {
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Corner, SpiralCorner.BottomRight)
            .SetValue(RotatedPillarBlock.RotatedPillarBlockAxisProperty, DirectionAxis.X));
    }

    private static EnumProperty<SpiralCorner> Corner { get; } = new("diagonal", typeof(SpiralCorner),
        SpiralCorner.All);

    public override bool IsSolidRender(BlockState state) => false;

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        Direction facing = placer.GetDirection();
        DirectionAxis axis = placer.IsSneaking() ? DirectionAxis.Y : facing.Axis;
        return DefaultBlockState.SetValue(RotatedPillarBlock.RotatedPillarBlockAxisProperty, axis)
            .SetValue(Corner, axis == DirectionAxis.Y
                ? FlatCorner(facing)
                : SpiralCorner.Of(facing == Direction.North || facing == Direction.East, hitY > Middle));
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        DirectionAxis axis = AxisOf(state);
        if (rotation == Rotation.Clockwise180 || axis == DirectionAxis.X && rotation == Rotation.Clockwise90
                                              || axis == DirectionAxis.Z && rotation == Rotation.Counterclockwise90)
            state = state.SetValue(Corner, state.GetValue(Corner).FlipSideways());
        if (axis == DirectionAxis.Y || rotation != Rotation.Clockwise90 && rotation != Rotation.Counterclockwise90)
            return state;
        return state.SetValue(RotatedPillarBlock.RotatedPillarBlockAxisProperty,
            axis == DirectionAxis.X ? DirectionAxis.Z : DirectionAxis.X);
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        DirectionAxis axis = AxisOf(state);
        SpiralCorner corner = state.GetValue(Corner);
        if (mirror.Type == MirrorType.LeftRight && axis != DirectionAxis.X)
            corner = corner.FlipSideways();
        else if (mirror.Type == MirrorType.FrontBack && axis != DirectionAxis.Z)
            corner = corner.FlipUpright();
        return state.SetValue(Corner, corner);
    }

    public override BlockState GetBlockState(int data)
    {
        DirectionAxis axis = (data & XBit) != 0 ? DirectionAxis.X :
            (data & ZBit) != 0 ? DirectionAxis.Z : DirectionAxis.Y;
        return DefaultBlockState.SetValue(Corner, SpiralCorner.At(data & CornerMask))
            .SetValue(RotatedPillarBlock.RotatedPillarBlockAxisProperty, axis);
    }

    public override int ConvertBlockStateToLegacyData(BlockState state)
    {
        DirectionAxis axis = AxisOf(state);
        return state.GetValue(Corner).Index | (axis == DirectionAxis.X ? XBit : axis == DirectionAxis.Z ? ZBit : 0);
    }

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this,
            new Property[] { RotatedPillarBlock.RotatedPillarBlockAxisProperty, Corner }, 2);
    }

    private static DirectionAxis AxisOf(BlockState state)
    {
        return state.GetValue(RotatedPillarBlock.RotatedPillarBlockAxisProperty);
    }

    private static SpiralCorner FlatCorner(Direction facing)
    {
        return facing.Data3D switch
        {
            (int)DirectionId.South => SpiralCorner.BottomLeft,
            (int)DirectionId.East => SpiralCorner.TopLeft,
            (int)DirectionId.West => SpiralCorner.BottomRight,
            _ => SpiralCorner.TopRight
        };
    }
}

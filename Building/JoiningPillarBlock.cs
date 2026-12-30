using System.Collections.Generic;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Building;

public sealed class JoiningPillarBlock : BoxedBlock
{
    private const int XBit = 4;
    private const int ZBit = 8;
    private const int SideCount = 6;
    private const int JoinCount = 1 << SideCount;

    private static readonly AABB s_core = PixelBox.Make(2, 2, 2, 14, 14, 14);

    private static readonly AABB[] s_arms =
    {
        PixelBox.Make(2, 0, 2, 14, 2, 14), PixelBox.Make(2, 14, 2, 14, 16, 14), PixelBox.Make(2, 2, 0, 14, 14, 2),
        PixelBox.Make(2, 2, 14, 14, 14, 16), PixelBox.Make(0, 2, 2, 2, 14, 14), PixelBox.Make(14, 2, 2, 16, 14, 14)
    };

    private static readonly AABB[] s_ends =
    {
        PixelBox.Make(0, 0, 0, 16, 3, 16), PixelBox.Make(0, 13, 0, 16, 16, 16), PixelBox.Make(0, 0, 0, 16, 16, 3),
        PixelBox.Make(0, 0, 13, 16, 16, 16), PixelBox.Make(0, 0, 0, 3, 16, 16), PixelBox.Make(13, 0, 0, 16, 16, 16)
    };

    private static readonly BooleanProperty[] s_joins =
    {
        MakeJoin("down"), MakeJoin("up"), MakeJoin("north"), MakeJoin("south"), MakeJoin("west"), MakeJoin("east")
    };

    private static readonly AABB[][] s_alongX = MakeShapes(DirectionAxis.X);
    private static readonly AABB[][] s_alongY = MakeShapes(DirectionAxis.Y);
    private static readonly AABB[][] s_alongZ = MakeShapes(DirectionAxis.Z);

    internal JoiningPillarBlock() : base(Material.Stone, MaterialColor.Stone)
    {
        DerivedInit();
        BlockState state = StateDefinition.Any()
            .SetValue(RotatedPillarBlock.RotatedPillarBlockAxisProperty, DirectionAxis.Y);
        foreach (BooleanProperty join in s_joins)
            state = state.SetValue(join, false);
        RegisterDefaultState(state);
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return WithAxis(direction.Axis);
    }

    public override BlockState FillVirtualBlockStateProperties(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        DirectionAxis axis = AxisOf(state);
        foreach (Direction side in Direction.Values)
        {
            BlockState next = levelSource.GetBlockState(pos.Relative(side));
            state = state.SetValue(s_joins[side.Data3D],
                next.GetBlock() == this && (side.Axis == axis || side.Axis == AxisOf(next)));
        }

        return state;
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        DirectionAxis axis = AxisOf(state);
        if (axis == DirectionAxis.Y || rotation != Rotation.Clockwise90 && rotation != Rotation.Counterclockwise90)
            return state;
        return WithAxis(axis == DirectionAxis.X ? DirectionAxis.Z : DirectionAxis.X);
    }

    public override BlockState GetBlockState(int data)
    {
        return WithAxis((data & XBit) != 0 ? DirectionAxis.X :
            (data & ZBit) != 0 ? DirectionAxis.Z : DirectionAxis.Y);
    }

    public override int ConvertBlockStateToLegacyData(BlockState state)
    {
        DirectionAxis axis = AxisOf(state);
        return axis == DirectionAxis.X ? XBit : axis == DirectionAxis.Z ? ZBit : 0;
    }

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        var properties = new Property[SideCount + 1];
        properties[0] = RotatedPillarBlock.RotatedPillarBlockAxisProperty;
        for (int i = 0; i < SideCount; ++i)
            properties[i + 1] = s_joins[i];
        return new BlockStateDefinition(this, properties, SideCount + 1);
    }

    protected override AABB[] GetBoxes(BlockState state)
    {
        int joins = 0;
        for (int i = 0; i < SideCount; ++i)
            joins |= state.GetValue(s_joins[i]) ? 1 << i : 0;
        DirectionAxis axis = AxisOf(state);
        return (axis == DirectionAxis.X ? s_alongX : axis == DirectionAxis.Z ? s_alongZ : s_alongY)[joins];
    }

    private BlockState WithAxis(DirectionAxis axis)
    {
        return DefaultBlockState.SetValue(RotatedPillarBlock.RotatedPillarBlockAxisProperty, axis);
    }

    private static DirectionAxis AxisOf(BlockState state)
    {
        return state.GetValue(RotatedPillarBlock.RotatedPillarBlockAxisProperty);
    }

    private static BooleanProperty MakeJoin(string name) => (BooleanProperty)BooleanProperty.Create(name);

    private static AABB[][] MakeShapes(DirectionAxis axis)
    {
        var shapes = new AABB[JoinCount][];
        for (int joins = 0; joins < JoinCount; ++joins)
        {
            var boxes = new List<AABB> { s_core };
            foreach (Direction side in Direction.Values)
            {
                if ((joins & 1 << side.Data3D) != 0)
                    boxes.Add(s_arms[side.Data3D]);
                else if (side.Axis == axis)
                    boxes.Add(s_ends[side.Data3D]);
            }

            shapes[joins] = boxes.ToArray();
        }

        return shapes;
    }
}

using System;
using ArcTwilightForest.Building;
using ArcTwilightForest.Geometry;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcTwilightForest.Candles;

public sealed class WallSkullCandleBlock : SkullCandleBlock
{
    internal const double CandleLift = 0.75;
    internal const double CandleReach = 0.25;

    private static readonly AABB s_skull = PixelBox.Make(4, 4, 8, 12, 12, 16);
    private static readonly AABB[][] s_shapes =
        Array.ConvertAll(Direction.Values.ToArray(), side => new[] { PixelBox.Turn(s_skull, side) });

    private static readonly Vector3d[][][] s_flames = Array.ConvertAll(Direction.Values.ToArray(),
        side => CandleLayout.Shift(side.StepX * -CandleReach, CandleLift, side.StepZ * -CandleReach));

    internal WallSkullCandleBlock(SkullKind kind) : base(kind)
    {
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Facing, Direction.North).SetValue(Candles, 1)
            .SetValue(CandleLighting.Property, CandleLighting.None));
    }

    internal static DirectionProperty Facing => HorizontalDirectionalBlock.Facing;

    public override BlockState Rotate(BlockState state, Rotation rotation) =>
        state.SetValue(Facing, rotation.Rotate(state.GetValue(Facing)));

    public override BlockState Mirror(BlockState state, Mirror mirror) =>
        state.SetValue(Facing, mirror.Apply(state.GetValue(Facing)));

    public override BlockStateDefinition CreateBlockStateDefinition() =>
        new(this, new Property[] { Facing, Candles, CandleLighting.Property }, 3);

    internal override BlockState GetBareSkull(BlockState state) =>
        SkullBlock.FromType(Kind.Type, true).WallState(state.GetValue(Facing));

    protected override AABB[] GetBoxes(BlockState state) => s_shapes[state.GetValue(Facing).Data3D];

    private protected override Vector3d[] FindFlames(BlockState state) =>
        s_flames[state.GetValue(Facing).Data3D][state.GetValue(Candles)];
}

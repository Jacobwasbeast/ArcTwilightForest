using ArcTwilightForest.Building;
using ArcTwilightForest.Geometry;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcTwilightForest.Candles;

public sealed class StandingSkullCandleBlock : SkullCandleBlock
{
    internal const double CandleLift = 0.45;
    private const int Turns = 16;

    private static readonly AABB s_skull = PixelBox.Make(4, 0, 4, 12, 8, 12);
    private static readonly Vector3d[][] s_flames = CandleLayout.Shift(0.0, CandleLift, 0.0);
    private static readonly AABB[][] s_shapes = MakeShapes();

    internal StandingSkullCandleBlock(SkullKind kind) : base(kind)
    {
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(SkullBlock.Rotation, 0).SetValue(Candles, 1)
            .SetValue(CandleLighting.Property, CandleLighting.None));
    }

    public override BlockState Rotate(BlockState state, Rotation rotation) =>
        state.SetValue(SkullBlock.Rotation, rotation.Rotate(state.GetValue(SkullBlock.Rotation), Turns));

    public override BlockState Mirror(BlockState state, Mirror mirror) =>
        state.SetValue(SkullBlock.Rotation, mirror.Apply(state.GetValue(SkullBlock.Rotation), Turns));

    public override BlockStateDefinition CreateBlockStateDefinition() =>
        new(this, new Property[] { SkullBlock.Rotation, Candles, CandleLighting.Property }, 3);

    internal override BlockState GetBareSkull(BlockState state) =>
        SkullBlock.FromType(Kind.Type, false).FloorState(state.GetValue(SkullBlock.Rotation));

    protected override AABB[] GetBoxes(BlockState state) => s_shapes[state.GetValue(Candles)];

    private protected override Vector3d[] FindFlames(BlockState state) => s_flames[state.GetValue(Candles)];

    private static AABB[][] MakeShapes()
    {
        var shapes = new AABB[CandleLayout.Most + 1][];
        for (int count = 0; count < shapes.Length; ++count)
        {
            AABB candles = CandleLayout.GetBox(count);
            shapes[count] = new[]
            {
                s_skull, AABB.NewPermanent(candles.MinX, candles.MinY + s_skull.MaxY, candles.MinZ, candles.MaxX,
                    candles.MaxY + s_skull.MaxY, candles.MaxZ)
            };
        }

        return shapes;
    }
}

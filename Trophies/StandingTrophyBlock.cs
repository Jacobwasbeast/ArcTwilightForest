using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcTwilightForest.Trophies;

public sealed class StandingTrophyBlock : TrophyBlock
{
    private const int Turns = 16;

    internal StandingTrophyBlock(TrophyKind kind) : base(kind)
    {
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(SkullBlock.Rotation, 0).SetValue(Powered, false));
    }

    public override BlockState Rotate(BlockState state, Rotation rotation) =>
        state.SetValue(SkullBlock.Rotation, rotation.Rotate(state.GetValue(SkullBlock.Rotation), Turns));

    public override BlockState Mirror(BlockState state, Mirror mirror) =>
        state.SetValue(SkullBlock.Rotation, mirror.Apply(state.GetValue(SkullBlock.Rotation), Turns));

    public override BlockStateDefinition CreateBlockStateDefinition() =>
        new(this, new Property[] { SkullBlock.Rotation, Powered }, 2);

    protected override AABB[] GetBoxes(BlockState state) =>
        Kind.Outline.OnFloor(state.GetValue(SkullBlock.Rotation));
}

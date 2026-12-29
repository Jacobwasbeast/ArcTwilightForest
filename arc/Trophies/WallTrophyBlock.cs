using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcTwilightForest.Trophies;

public sealed class WallTrophyBlock : TrophyBlock
{
    internal WallTrophyBlock(TrophyKind kind) : base(kind)
    {
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Facing, Direction.North).SetValue(Powered, false));
    }

    private static DirectionProperty Facing => HorizontalDirectionalBlock.Facing;

    public override BlockState Rotate(BlockState state, Rotation rotation) =>
        state.SetValue(Facing, rotation.Rotate(state.GetValue(Facing)));

    public override BlockState Mirror(BlockState state, Mirror mirror) =>
        state.SetValue(Facing, mirror.Apply(state.GetValue(Facing)));

    public override BlockStateDefinition CreateBlockStateDefinition() =>
        new(this, new Property[] { Facing, Powered }, 2);

    protected override AABB[] GetBoxes(BlockState state) =>
        Kind.Outline.OnWall(state.GetValue(Facing));
}

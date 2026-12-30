using System;
using ArcTwilightForest.Building;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Woods.Signs;

internal sealed class CeilingHangingSignBlock : HangingSignBlock
{
    private const int Turns = 16;
    private const int QuarterTurn = Turns / 4;
    private const float DegreesPerTurn = 360.0f / Turns;
    private const float HalfCircle = 180.0f;

    private static readonly AABB s_shape = AABB.NewPermanent(0.1875, 0.0, 0.1875, 0.8125, 1.0, 0.8125);
    private static readonly AABB s_alongX = AABB.NewPermanent(0.0625, 0.0, 0.4375, 0.9375, 0.625, 0.5625);
    private static readonly AABB s_alongZ = AABB.NewPermanent(0.4375, 0.0, 0.0625, 0.5625, 0.625, 0.9375);

    internal CeilingHangingSignBlock()
    {
        StoresAllStates = true;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(StandingSignBlock.Rotation, 0).SetValue(Attached, false));
    }

    internal static AbstractProperty<bool> Attached { get; } =
        (AbstractProperty<bool>)BooleanProperty.Create("attached");

    internal override float GetTurn(BlockState state) => state.GetValue(StandingSignBlock.Rotation) * DegreesPerTurn;

    internal override DirectionAxis GetAxis(BlockState state)
    {
        int turn = state.GetValue(StandingSignBlock.Rotation);
        if (turn % QuarterTurn != 0)
            return null;
        return turn / QuarterTurn % 2 == 0 ? DirectionAxis.Z : DirectionAxis.X;
    }

    internal BlockState FindState(Level level, BlockPos pos, Player player)
    {
        BlockPos above = pos.Above();
        if (!IsHeld(level, pos))
            return null;
        Direction ahead = player.GetDirection();
        bool isAttached = player.IsSneaking() || !SturdySides.Has(level, above, Direction.Down) &&
            !IsInLine(level.GetBlockState(above), ahead);
        float facing = isAttached ? player.YRot : ahead.ToYRot();
        int turn = (int)MathF.Floor((facing + HalfCircle) / DegreesPerTurn + 0.5f) & (Turns - 1);
        return DefaultBlockState.SetValue(StandingSignBlock.Rotation, turn).SetValue(Attached, isAttached);
    }

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        DirectionAxis axis = GetAxis(state);
        if (axis == null)
            return s_shape;
        return axis == DirectionAxis.Z ? s_alongX : s_alongZ;
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (IsHeld(level, pos))
            return;
        SpawnResources(level, pos, state, 0);
        level.RemoveBlock(pos);
    }

    public override BlockState GetBlockState(int data) => DefaultBlockState;

    public override int ConvertBlockStateToLegacyData(BlockState state) => 0;

    public override BlockState Rotate(BlockState state, Rotation rotation) =>
        state.SetValue(StandingSignBlock.Rotation, rotation.Rotate(state.GetValue(StandingSignBlock.Rotation), Turns));

    public override BlockState Mirror(BlockState state, Mirror mirror) =>
        state.SetValue(StandingSignBlock.Rotation, mirror.Apply(state.GetValue(StandingSignBlock.Rotation), Turns));

    public override BlockStateDefinition CreateBlockStateDefinition() =>
        new(this, new Property[] { StandingSignBlock.Rotation, Attached }, 2);

    private static bool IsInLine(BlockState support, Direction ahead) =>
        support.GetBlock() is HangingSignBlock sign && sign.GetAxis(support) == ahead.Axis;

    private static bool IsHeld(Level level, BlockPos pos)
    {
        BlockPos above = pos.Above();
        return level.GetBlock(above) is HangingSignBlock || CanSupportCenter(level, above, Direction.Down);
    }
}

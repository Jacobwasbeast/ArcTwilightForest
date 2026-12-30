using ArcTwilightForest.Building;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Woods.Signs;

internal sealed class WallHangingSignBlock : HangingSignBlock
{
    private static readonly AABB s_alongX = AABB.NewPermanent(0.0, 0.0, 0.375, 1.0, 1.0, 0.625);
    private static readonly AABB s_alongZ = AABB.NewPermanent(0.375, 0.0, 0.0, 0.625, 1.0, 1.0);
    private static readonly AABB s_beamAlongX = AABB.NewPermanent(0.0, 0.875, 0.375, 1.0, 1.0, 0.625);
    private static readonly AABB s_beamAlongZ = AABB.NewPermanent(0.375, 0.875, 0.0, 0.625, 1.0, 1.0);

    internal WallHangingSignBlock()
    {
        StoresAllStates = true;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(WallSignBlock.Facing, Direction.North));
    }

    internal override float GetTurn(BlockState state) => state.GetValue(WallSignBlock.Facing).ToYRot();

    internal override DirectionAxis GetAxis(BlockState state) => state.GetValue(WallSignBlock.Facing).Axis;

    internal BlockState FindState(Level level, BlockPos pos, Player player, Direction clicked)
    {
        Direction toWall = clicked.Axis == DirectionAxis.Y ? player.GetDirection().GetClockWise() : clicked;
        Direction facing = player.GetDirection().GetOpposite();
        if (facing.Axis == toWall.Axis)
            facing = toWall.GetClockWise();
        BlockState state = DefaultBlockState.SetValue(WallSignBlock.Facing, facing);
        return IsHeldBy(level, pos, facing.GetClockWise()) || IsHeldBy(level, pos, facing.GetCounterClockWise())
            ? state
            : null;
    }

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos) =>
        GetAxis(state) == DirectionAxis.Z ? s_alongX : s_alongZ;

    public override AABB GetClipAABB(BlockState state, LevelSource levelSource, BlockPos pos) =>
        GetAxis(state) == DirectionAxis.Z ? s_beamAlongX : s_beamAlongZ;

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
    }

    public override BlockState GetBlockState(int data) => DefaultBlockState;

    public override int ConvertBlockStateToLegacyData(BlockState state) => 0;

    public override BlockState Rotate(BlockState state, Rotation rotation) =>
        state.SetValue(WallSignBlock.Facing, rotation.Rotate(state.GetValue(WallSignBlock.Facing)));

    public override BlockState Mirror(BlockState state, Mirror mirror) =>
        Rotate(state, mirror.GetRotation(state.GetValue(WallSignBlock.Facing)));

    public override BlockStateDefinition CreateBlockStateDefinition() =>
        new(this, new Property[] { WallSignBlock.Facing }, 1);

    private static bool IsHeldBy(Level level, BlockPos pos, Direction side)
    {
        BlockPos beside = pos.Relative(side);
        BlockState state = level.GetBlockState(beside);
        return state.GetBlock() is WallHangingSignBlock
            ? state.GetValue(WallSignBlock.Facing).Axis != side.Axis
            : SturdySides.Has(level, beside, side.GetOpposite());
    }
}

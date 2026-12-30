using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Thorns;

public sealed class ThornRoseBlock : Bush
{
    private static readonly AABB s_shape = AABB.NewPermanent(0.1, 0.1, 0.1, 0.9, 0.9, 0.9);

    internal ThornRoseBlock()
    {
        SetTicking(false);
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(DirectionalBlock.Facing, Direction.UP));
    }

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos) => s_shape;

    public override bool MayPlace(Level level, BlockPos pos, Direction direction)
    {
        return level.GetBlockState(pos).GetMaterial().IsReplaceable() && IsHeld(level, pos, direction);
    }

    public override bool CanSurvive(Level level, BlockPos pos, BlockState state)
    {
        return state.GetBlock() != this || IsHeld(level, pos, state.GetValue(DirectionalBlock.Facing));
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return DefaultBlockState.SetValue(DirectionalBlock.Facing, direction);
    }

    public override BlockState GetBlockState(int data)
    {
        return DefaultBlockState.SetValue(DirectionalBlock.Facing, Direction.From3DDataValue(data));
    }

    public override int ConvertBlockStateToLegacyData(BlockState state)
    {
        return state.GetValue(DirectionalBlock.Facing).Data3D;
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return state.SetValue(DirectionalBlock.Facing, rotation.Rotate(state.GetValue(DirectionalBlock.Facing)));
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        return state.SetValue(DirectionalBlock.Facing, mirror.Apply(state.GetValue(DirectionalBlock.Facing)));
    }

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { DirectionalBlock.Facing }, 1);
    }

    private static bool IsHeld(Level level, BlockPos pos, Direction facing)
    {
        BlockPos holder = pos.Relative(facing.GetOpposite());
        BlockState state = level.GetBlockState(holder);
        return TwilightThorns.HoldsLeaves(state.GetBlock()) ||
               state.GetBlockFaceShape(level, holder, facing) == BlockFaceShape.Solid;
    }
}

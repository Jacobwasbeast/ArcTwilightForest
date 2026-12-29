using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Castle;

public sealed class StrongholdShieldBlock : DirectionalBlock
{
    private const float BackHardness = 1.5f;
    private const float WrongToolRate = 100.0f;
    private const double Reach = 6.0;

    internal StrongholdShieldBlock() : base(Material.Stone, MaterialColor.Stone)
    {
        StoresAllStates = true;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Facing, Direction.Down));
    }

    public override PistonPushReaction GetPistonPushReaction(BlockState state) => PistonPushReaction.Block;

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        Direction looking = Direction.GetNearestLookingDirection(placer);
        return DefaultBlockState.SetValue(Facing,
            looking.Axis == DirectionAxis.Y ? looking.GetOpposite() : looking);
    }

    public override float GetDestroyProgress(BlockState state, Player player, Level level, BlockPos pos)
    {
        return IsHitFromBehind(state, player, level, pos)
            ? player.GetDestroySpeed(GameBlocks.Stone.DefaultBlockState) / BackHardness / WrongToolRate
            : 0.0f;
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return state.SetValue(Facing, rotation.Rotate(state.GetValue(Facing)));
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        return state.SetValue(Facing, mirror.Apply(state.GetValue(Facing)));
    }

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Facing }, 1);
    }

    private static bool IsHitFromBehind(BlockState state, Player player, Level level, BlockPos pos)
    {
        Vec3 eye = player.GetEyePosition(1.0f);
        Vec3 look = player.GetViewVector(1.0f);
        HitResult hit = level.Clip(eye,
            new Vec3(eye.X + look.X * Reach, eye.Y + look.Y * Reach, eye.Z + look.Z * Reach));
        if (hit == null || hit.AsBlockPos != pos)
            return false;
        Direction facing = state.GetValue(Facing);
        return hit.Direction == (facing.Axis == DirectionAxis.Y ? facing : facing.GetOpposite());
    }
}

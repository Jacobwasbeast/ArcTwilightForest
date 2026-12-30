using ArcTwilightForest.Building;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Sliders;

public sealed class SliderBlock : BoxedBlock
{
    private const int Interval = 80;
    private const int DelayTicks = 20;
    private const int MostDelay = 3;
    private const double Range = 32.0;

    private static readonly AABB[] s_upright = { PixelBox.Make(5, 0, 5, 11, 16, 11) };
    private static readonly AABB[] s_alongX = { PixelBox.Make(0, 5, 5, 16, 11, 11) };
    private static readonly AABB[] s_alongZ = { PixelBox.Make(5, 5, 0, 11, 11, 16) };

    internal SliderBlock() : base(Material.Metal, MaterialColor.Dirt)
    {
        StoresAllStates = true;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Axis, DirectionAxis.Y).SetValue(Delay, 0));
    }

    internal static EnumProperty<DirectionAxis> Axis => RotatedPillarBlock.RotatedPillarBlockAxisProperty;

    private static IntegerProperty Delay { get; } = (IntegerProperty)IntegerProperty.Create("delay", 0, MostDelay);

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer) =>
        DefaultBlockState.SetValue(Axis, direction.Axis);

    public override void OnPlace(Level level, BlockPos pos, BlockState state) => Schedule(level, pos, state);

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        if (level.IsClientSide)
            return;
        if (IsWatched(level, pos, state))
            level.AddEntity(new SlidingTrap(level, pos, state));
        Schedule(level, pos, state);
    }

    public override void EntityInside(Level level, BlockPos pos, BlockState state, Entity entity)
    {
        if (!level.IsClientSide)
            SlidingTrap.Slice(entity, pos.X + 0.5, pos.Z + 0.5);
    }

    public override BlockStateDefinition CreateBlockStateDefinition() =>
        new(this, new Property[] { Axis, Delay }, 2);

    protected override AABB[] GetBoxes(BlockState state)
    {
        DirectionAxis axis = state.GetValue(Axis);
        return axis == DirectionAxis.X ? s_alongX : axis == DirectionAxis.Z ? s_alongZ : s_upright;
    }

    private static bool IsWatched(Level level, BlockPos pos, BlockState state)
    {
        if (IsNearPlayer(level, pos))
            return true;
        foreach (Direction side in Direction.Values)
        {
            if (side.Axis != state.GetValue(Axis))
                continue;
            for (BlockPos next = pos.Relative(side); level.GetBlockState(next) == state; next = next.Relative(side))
            {
                if (IsNearPlayer(level, next))
                    return true;
            }
        }

        return false;
    }

    private static bool IsNearPlayer(Level level, BlockPos pos) =>
        level.GetNearestPlayer(pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5, Range, false, double.MaxValue) != null;

    private void Schedule(Level level, BlockPos pos, BlockState state)
    {
        long time = level.GetGameTime() - state.GetValue(Delay) * DelayTicks;
        level.AddToTickNextTick(pos, this, Interval - (int)(time % Interval));
    }
}

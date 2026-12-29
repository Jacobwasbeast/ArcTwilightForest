using System.Collections.Generic;
using ArcTwilightForest.Building;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Ropes;

public sealed class RopeBlock : BoxedBlock
{
    private const int XBit = 1;
    private const int ZBit = 2;
    private const int NoYBit = 4;
    private const int ShapeCount = 8;
    private const double Leeway = 1.0e-5;
    private static readonly AABB s_alongX = PixelBox.Make(0, 6.5, 6.5, 16, 9.5, 9.5);
    private static readonly AABB s_alongY = PixelBox.Make(6.5, 0, 6.5, 9.5, 16, 9.5);
    private static readonly AABB s_alongZ = PixelBox.Make(6.5, 6.5, 0, 9.5, 9.5, 16);
    private static readonly AABB[][] s_shapes = MakeShapes();

    internal RopeBlock() : base(Material.Decoration, MaterialColor.None)
    {
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(X, false).SetValue(Y, true).SetValue(Z, false));
        SetClimbable();
    }

    private static BooleanProperty X { get; } = (BooleanProperty)BooleanProperty.Create("x");
    private static BooleanProperty Y { get; } = (BooleanProperty)BooleanProperty.Create("y");
    private static BooleanProperty Z { get; } = (BooleanProperty)BooleanProperty.Create("z");

    public override bool ActsAsScaffolding => true;

    internal static BooleanProperty Along(Direction direction)
    {
        if (direction.Axis == DirectionAxis.X)
            return X;
        return direction.Axis == DirectionAxis.Y ? Y : Z;
    }

    internal bool Holds(LevelSource levelSource, BlockPos pos, Direction direction)
    {
        if (direction == Direction.Down)
            return false;
        BlockState state = levelSource.GetBlockState(pos);
        return state.GetBlock() == this && state.GetValue(Along(direction))
               || SturdySides.HasOrLeaves(levelSource, pos, direction.GetOpposite());
    }

    internal BlockState Stretch(Direction direction)
    {
        return StateDefinition.Any().SetValue(X, false).SetValue(Y, false).SetValue(Z, false)
            .SetValue(Along(direction), true);
    }

    internal bool CanHang(Level level, BlockPos pos, BlockState state)
    {
        return state.GetValue(X) && (HoldsAt(level, pos, Direction.West) || HoldsAt(level, pos, Direction.East))
               || state.GetValue(Y) && HoldsAt(level, pos, Direction.UP)
               || state.GetValue(Z) && (HoldsAt(level, pos, Direction.North) || HoldsAt(level, pos, Direction.South));
    }

    public override bool MayPlace(Level level, BlockPos pos, Direction direction)
    {
        return base.MayPlace(level, pos, direction) && CanHang(level, pos, Stretch(direction));
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return Stretch(direction);
    }

    public override void OnPlace(Level level, BlockPos pos, BlockState state) => Recheck(level, pos);

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        Recheck(level, pos);
    }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        if (level.IsClientSide)
            return;
        BlockState kept = state;
        int dropped = 0;
        Loosen(level, pos, X, Direction.West, Direction.East, ref kept, ref dropped);
        Loosen(level, pos, Y, Direction.UP, null, ref kept, ref dropped);
        Loosen(level, pos, Z, Direction.North, Direction.South, ref kept, ref dropped);
        if (!kept.GetValue(X) && !kept.GetValue(Y) && !kept.GetValue(Z))
        {
            level.DestroyBlock(pos, true);
        }
        else if (dropped > 0)
        {
            level.SetBlockAndUpdate(pos, kept);
            for (int i = 0; i < dropped; ++i)
                SpawnResources(level, pos, DefaultBlockState, 0);
        }
    }

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        if (entity == null || entity.IsSneaking() || entity.BoundingBox.MinY < pos.Y + s_alongX.MaxY - Leeway)
            return;
        if (state.GetValue(X))
            AddCollisionAABB(pos, entityBox, collidingBoxes, s_alongX);
        if (state.GetValue(Z))
            AddCollisionAABB(pos, entityBox, collidingBoxes, s_alongZ);
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return rotation == Rotation.Clockwise90 || rotation == Rotation.Counterclockwise90
            ? state.SetValue(X, state.GetValue(Z)).SetValue(Z, state.GetValue(X))
            : state;
    }

    public override BlockState GetBlockState(int data)
    {
        return DefaultBlockState.SetValue(X, (data & XBit) != 0).SetValue(Y, (data & NoYBit) == 0)
            .SetValue(Z, (data & ZBit) != 0);
    }

    public override int ConvertBlockStateToLegacyData(BlockState state) => IndexOf(state);

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { X, Y, Z }, 3);
    }

    public override PistonPushReaction GetPistonPushReaction(BlockState state) => PistonPushReaction.Destroy;

    protected override AABB[] GetBoxes(BlockState state) => s_shapes[IndexOf(state)];

    private bool HoldsAt(Level level, BlockPos pos, Direction direction)
    {
        return Holds(level, pos.Relative(direction), direction);
    }

    private void Recheck(Level level, BlockPos pos)
    {
        if (!level.IsClientSide)
            level.AddToTickNextTick(pos, this, 1);
    }

    private void Loosen(Level level, BlockPos pos, BooleanProperty along, Direction first, Direction second,
        ref BlockState kept, ref int dropped)
    {
        if (!kept.GetValue(along) || IsAnchored(level, pos, first) || second != null && IsAnchored(level, pos, second))
            return;
        kept = kept.SetValue(along, false);
        ++dropped;
    }

    private bool IsAnchored(Level level, BlockPos pos, Direction direction)
    {
        while (level.GetBlock(pos) == this)
        {
            pos = pos.Relative(direction);
            if (!Holds(level, pos, direction))
                return false;
        }

        return true;
    }

    private static int IndexOf(BlockState state)
    {
        return (state.GetValue(X) ? XBit : 0) | (state.GetValue(Z) ? ZBit : 0) | (state.GetValue(Y) ? 0 : NoYBit);
    }

    private static AABB[][] MakeShapes()
    {
        var shapes = new AABB[ShapeCount][];
        for (int i = 0; i < ShapeCount; ++i)
        {
            var boxes = new List<AABB>();
            if ((i & XBit) != 0)
                boxes.Add(s_alongX);
            if ((i & NoYBit) == 0)
                boxes.Add(s_alongY);
            if ((i & ZBit) != 0)
                boxes.Add(s_alongZ);
            shapes[i] = boxes.Count == 0 ? new[] { s_alongY } : boxes.ToArray();
        }

        return shapes;
    }
}

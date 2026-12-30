using System;
using System.Collections.Generic;
using ArcTwilightForest.Building;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Threads;

public sealed class RedThreadBlock : BoxedBlock, IEntityBlock
{
    private const double Depth = 0.0625;
    private static readonly AABB[] s_none = Array.Empty<AABB>();
    private static readonly AABB[][] s_shapes = MakeShapes();

    internal RedThreadBlock() : base(Material.Decoration, MaterialColor.Fire)
    {
        BlockEntity = true;
        StoresAllStates = true;
        DerivedInit();
        RegisterDefaultState(SideFlags.Clear(StateDefinition.Any()));
    }

    public BlockEntity NewBlockEntity(Level level, int data) => TwilightThreads.ThreadType.Instantiate();

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    public override PistonPushReaction GetPistonPushReaction(BlockState state) => PistonPushReaction.Destroy;

    public override AABB GetClipAABB(BlockState state, LevelSource levelSource, BlockPos pos) => NullAABB;

    public override bool CanSurvive(Level level, BlockPos pos, BlockState state) =>
        SideFlags.GetMask(DropLooseSides(level, pos, state)) != 0;

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer) =>
        SideFlags.With(DefaultBlockState, direction.GetOpposite(), true);

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (level.IsClientSide)
            return;
        BlockState held = DropLooseSides(level, pos, state);
        if (SideFlags.GetMask(held) == 0)
            level.DestroyBlock(pos, true);
        else if (held != state)
            level.SetBlockAndUpdate(pos, held);
    }

    public override BlockState Rotate(BlockState state, Rotation rotation) => SideFlags.Rotate(state, rotation);

    public override BlockState Mirror(BlockState state, Mirror mirror) => SideFlags.Mirror(state, mirror);

    public override BlockStateDefinition CreateBlockStateDefinition() =>
        new(this, SideFlags.All, (uint)SideFlags.All.Length);

    internal static bool Connects(LevelSource levelSource, BlockPos pos, BlockState state, Direction face,
        Direction arm)
    {
        if (SideFlags.Has(state, arm))
            return true;
        BlockPos beside = pos.Relative(arm);
        BlockState next = levelSource.GetBlockState(beside);
        if (next.GetBlock() is RedThreadBlock && SideFlags.Has(next, face))
            return true;
        BlockState corner = levelSource.GetBlockState(beside.Relative(face));
        return corner.GetBlock() is RedThreadBlock && SideFlags.Has(corner, arm.GetOpposite()) &&
               !SturdySides.Has(levelSource, beside, arm.GetOpposite());
    }

    internal static Direction FindWall(Level level, BlockPos pos, BlockState state, Direction preferred, Vec3 look)
    {
        if (preferred != null && CanAdd(level, pos, state, preferred))
            return preferred;
        Direction nearest = null;
        double best = double.NegativeInfinity;
        foreach (Direction side in Direction.Values)
        {
            double closeness = look.X * side.StepX + look.Y * side.StepY + look.Z * side.StepZ;
            if (closeness <= best || !CanAdd(level, pos, state, side))
                continue;
            nearest = side;
            best = closeness;
        }

        return nearest;
    }

    protected override AABB[] GetBoxes(BlockState state) => s_shapes[SideFlags.GetMask(state)];

    protected override AABB[] GetSolidBoxes(BlockState state) => s_none;

    private static bool CanAdd(Level level, BlockPos pos, BlockState state, Direction side) =>
        !SideFlags.Has(state, side) && Holds(level, pos, side);

    private static bool Holds(Level level, BlockPos pos, Direction side) =>
        SturdySides.Has(level, pos.Relative(side), side.GetOpposite());

    private static BlockState DropLooseSides(Level level, BlockPos pos, BlockState state)
    {
        foreach (Direction side in Direction.Values)
            if (SideFlags.Has(state, side) && !Holds(level, pos, side))
                state = SideFlags.With(state, side, false);
        return state;
    }

    private static AABB[][] MakeShapes()
    {
        var shapes = new AABB[1 << SideFlags.All.Length][];
        shapes[0] = new[] { FullBlockShape };
        for (int mask = 1; mask < shapes.Length; ++mask)
        {
            var boxes = new List<AABB>();
            foreach (Direction side in Direction.Values)
                if ((mask & 1 << side.Data3D) != 0)
                    boxes.Add(AABB.NewPermanent(Start(side.StepX), Start(side.StepY), Start(side.StepZ),
                        End(side.StepX), End(side.StepY), End(side.StepZ)));
            shapes[mask] = boxes.ToArray();
        }

        return shapes;
    }

    private static double Start(int step) => step > 0 ? 1.0 - Depth : 0.0;

    private static double End(int step) => step < 0 ? Depth : 1.0;
}

using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Numerics;
using ArcTwilightForest.Building;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Fields;

public sealed class ForceFieldBlock : BoxedBlock
{
    private const int EnoughArms = 3;
    private static readonly BooleanProperty[] s_arms =
    {
        MakeArm("down"), MakeArm("up"), MakeArm("north"), MakeArm("south"), MakeArm("west"), MakeArm("east")
    };
    private static readonly ConcurrentDictionary<int, AABB[]> s_shapes = new();

    internal ForceFieldBlock(MaterialColor color) : base(Material.Glass, color)
    {
        StoresAllStates = true;
        DerivedInit();
        BlockState state = StateDefinition.Any();
        foreach (BooleanProperty arm in s_arms)
            state = state.SetValue(arm, false);
        RegisterDefaultState(state);
    }

    internal static int GetLinks(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        int links = GetArms(state);
        for (int i = s_arms.Length; i < FieldLink.Count; ++i)
        {
            FieldLink link = FieldLink.At(i);
            if (HasArm(state, link.First) && HasArm(state, link.Second)
                                          && (Continues(levelSource, pos, link.First, link.Second)
                                              || Continues(levelSource, pos, link.Second, link.First)))
                links |= 1 << i;
        }

        return links;
    }

    public override PistonPushReaction GetPistonPushReaction(BlockState state) => PistonPushReaction.Block;

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        BlockState state = DefaultBlockState;
        int fields = 0;
        foreach (Direction side in Direction.Values)
        {
            if (level.GetBlock(pos.Relative(side)) == this)
                ++fields;
        }

        foreach (Direction side in Direction.Values)
        {
            bool isLinked = side == direction.GetOpposite()
                            || (side == direction ? !placer.IsSneaking() : LinksTo(level, pos, side, fields));
            state = state.SetValue(s_arms[side.Data3D], isLinked);
        }

        return state;
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (level.IsClientSide)
            return;
        BlockState next = state;
        foreach (Direction side in Direction.Values)
        {
            if (pos.Relative(side) == fromPos && LinksTo(level, pos, side, CountArms(state)))
                next = next.SetValue(s_arms[side.Data3D], true);
        }

        if (next != state)
            level.SetBlockAndUpdate(pos, next);
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        BlockState turned = state;
        foreach (Direction side in Direction.Values)
            turned = turned.SetValue(s_arms[rotation.Rotate(side).Data3D], HasArm(state, side));
        return turned;
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        BlockState turned = state;
        foreach (Direction side in Direction.Values)
            turned = turned.SetValue(s_arms[mirror.Apply(side).Data3D], HasArm(state, side));
        return turned;
    }

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, s_arms, (uint)s_arms.Length);
    }

    protected override AABB[] GetBoxes(BlockState state) => GetShape(GetArms(state));

    protected override AABB[] GetBoxesAt(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return GetShape(GetLinks(state, levelSource, pos));
    }

    protected override AABB[] GetSolidBoxesAt(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return GetBoxesAt(state, levelSource, pos);
    }

    private bool LinksTo(Level level, BlockPos pos, Direction side, int links)
    {
        BlockPos beside = pos.Relative(side);
        return level.GetBlock(beside) == this
               || links < EnoughArms && SturdySides.Has(level, beside, side.GetOpposite());
    }

    private static bool Continues(LevelSource levelSource, BlockPos pos, Direction along, Direction across)
    {
        BlockPos beside = pos.Relative(along);
        BlockState state = levelSource.GetBlockState(beside);
        return state.GetBlock() is ForceFieldBlock
            ? HasArm(state, across)
            : SturdySides.Has(levelSource, beside, along.GetOpposite());
    }

    private static AABB[] GetShape(int links) => s_shapes.GetOrAdd(links, MakeShape);

    private static AABB[] MakeShape(int links)
    {
        var boxes = new List<AABB> { FieldLink.Core };
        for (int i = 0; i < FieldLink.Count; ++i)
        {
            if ((links & 1 << i) != 0)
                boxes.Add(FieldLink.At(i).Box);
        }

        return boxes.ToArray();
    }

    private static int GetArms(BlockState state)
    {
        int arms = 0;
        for (int i = 0; i < s_arms.Length; ++i)
        {
            if (state.GetValue(s_arms[i]))
                arms |= 1 << i;
        }

        return arms;
    }

    private static int CountArms(BlockState state) => BitOperations.PopCount((uint)GetArms(state));

    private static bool HasArm(BlockState state, Direction side) => state.GetValue(s_arms[side.Data3D]);

    private static BooleanProperty MakeArm(string name) => (BooleanProperty)BooleanProperty.Create(name);
}

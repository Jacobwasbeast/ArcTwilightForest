using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Building;

public sealed class NagastoneBlock : Block
{
    private const int SegmentEnds = 2;

    internal NagastoneBlock() : base(Material.Stone)
    {
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Shape, NagastoneShape.Solid));
    }

    internal static EnumProperty<NagastoneShape> Shape { get; } = new("variant", typeof(NagastoneShape),
        NagastoneShape.All);

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return Join(level, pos);
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        BlockState joined = Join(level, pos);
        if (joined != state)
            level.SetBlock(pos, joined, UpdateAll, false);
    }

    private BlockState Join(LevelSource level, BlockPos pos)
    {
        Direction first = null;
        Direction second = null;
        int found = 0;
        foreach (Direction side in Direction.Values)
        {
            if (!Continues(level.GetBlockState(pos.Relative(side)), side))
                continue;
            if (found++ == 0)
                first = side;
            else
                second = side;
            if (found == SegmentEnds)
                break;
        }

        return found == 0
            ? DefaultBlockState
            : DefaultBlockState.SetValue(Shape, NagastoneShape.Join(first, second ?? first));
    }

    private bool Continues(BlockState neighbor, Direction side)
    {
        return neighbor.GetBlock() == this || neighbor.GetBlock() is NagastoneHeadBlock
            && neighbor.GetValue(HorizontalDirectionalBlock.FacingProperty) == side;
    }

    public override BlockState GetBlockState(int data) => DefaultBlockState.SetValue(Shape, NagastoneShape.At(data));

    public override int ConvertBlockStateToLegacyData(BlockState state) => state.GetValue(Shape).Index;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Shape }, 1);
    }
}

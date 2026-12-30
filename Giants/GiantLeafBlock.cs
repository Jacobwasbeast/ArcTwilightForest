using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Giants;

public sealed class GiantLeafBlock : GiantBlock
{
    internal GiantLeafBlock() : base(Material.Leaves) =>
        RegisterDefaultState(StateDefinition.Any().SetValue(LeafBlock.CheckDecay, true));

    public override int ConvertBlockStateToLegacyData(BlockState state) => 0;

    public override BlockStateDefinition CreateBlockStateDefinition() =>
        new BlockStateDefinition(this, new Property[] { LeafBlock.CheckDecay }, 1);

    public override bool IsSolidRender(BlockState state) => false;

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction)
    {
        return BlockFaceShape.Undefined;
    }
}

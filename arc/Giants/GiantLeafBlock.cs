using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Giants;

public sealed class GiantLeafBlock : GiantBlock
{
    internal GiantLeafBlock() : base(Material.Leaves)
    {
    }

    public override bool IsSolidRender(BlockState state) => false;

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction)
    {
        return BlockFaceShape.Undefined;
    }
}

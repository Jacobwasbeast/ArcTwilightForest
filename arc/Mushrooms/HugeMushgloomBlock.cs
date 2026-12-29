using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Mushrooms;

public sealed class HugeMushgloomBlock : HugeMushroomBlock
{
    private const int CapSkin = 0;

    internal HugeMushgloomBlock() : base(Material.Wood, MaterialColor.ColorOrange, null, CapSkin)
    {
    }

    public override void DerivedInit()
    {
        StoresAllStates = true;
        base.DerivedInit();
    }

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        BlockState joined = state;
        foreach (Direction direction in Direction.Values)
        {
            if (level.GetBlock(pos.Relative(direction)) == this)
                joined = WithFace(joined, direction, false);
        }

        if (joined != state)
            level.SetBlock(pos, joined, UpdateClients, false);
    }

    public override BlockState GetBlockState(int data) => DefaultBlockState;

    public override int ConvertBlockStateToLegacyData(BlockState state) => 0;
}

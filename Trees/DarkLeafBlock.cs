using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Trees;

public sealed class DarkLeafBlock : TwilightLeafBlock
{
    private const int FullLightBlock = 15;

    private readonly Block _picked;

    internal DarkLeafBlock()
    {
        _picked = this;
        SetLightBlock(FullLightBlock);
    }

    internal DarkLeafBlock(Block picked) : this()
    {
        _picked = picked;
        RegisterDefaultState(DefaultBlockState.SetValue(Decayable, false));
    }

    public override bool CanProvideSupport(BlockState state, Direction direction, BlockSupportType supportType)
    {
        return true;
    }

    public override ItemInstance GetCloneItemInstance(Level level, BlockPos pos, BlockState state)
    {
        return new ItemInstance(_picked);
    }
}

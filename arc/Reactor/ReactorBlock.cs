using ArcTwilightForest.Tower;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Reactor;

public sealed class ReactorBlock : Block, IEntityBlock
{
    private const int Glow = 15;

    internal ReactorBlock() : base(Material.Wood, MaterialColor.Sand)
    {
        BlockEntity = true;
        StoresAllStates = true;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(VanishingBlock.Active, false));
    }

    public BlockEntity NewBlockEntity(Level level, int data) => TwilightReactor.ReactorType.Instantiate();

    public override int GetLightEmission(BlockState state) => state.GetValue(VanishingBlock.Active) ? Glow : 0;

    public override PistonPushReaction GetPistonPushReaction(BlockState state) => PistonPushReaction.Block;

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (!level.IsClientSide && !state.GetValue(VanishingBlock.Active) && IsFueled(level, pos))
            level.SetBlockAndUpdate(pos, state.SetValue(VanishingBlock.Active, true));
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        if (!level.IsClientSide)
            ReactorCore.Clear(level, pos);
    }

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { VanishingBlock.Active }, 1);
    }

    private static bool IsFueled(Level level, BlockPos pos)
    {
        foreach (Direction side in Direction.Values)
        {
            if (level.GetBlock(pos.Relative(side)) != GameBlocks.RedstoneBlock)
                return false;
        }

        return true;
    }
}

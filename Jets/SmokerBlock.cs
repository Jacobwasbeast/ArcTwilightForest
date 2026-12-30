using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Jets;

public class SmokerBlock : Block, IEntityBlock
{
    internal SmokerBlock(Material material, MaterialColor color) : base(material, color)
    {
        BlockEntity = true;
        StoresAllStates = true;
        DerivedInit();
    }

    public BlockEntity NewBlockEntity(Level level, int data) => TwilightJets.SmokerType.Instantiate();

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    internal virtual bool IsSmoking(BlockState state) => true;
}

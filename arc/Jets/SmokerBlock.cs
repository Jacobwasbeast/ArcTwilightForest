using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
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

    internal virtual bool IsSmoking(BlockState state) => true;
}

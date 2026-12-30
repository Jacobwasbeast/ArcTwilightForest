using ConsolesForever.Blocks.States;

namespace ArcTwilightForest.Trees;

public sealed class MangroveSaplingBlock : TwilightSaplingBlock
{
    internal MangroveSaplingBlock(SaplingGrowth growth) : base(growth)
    {
    }

    public override bool CanContainLiquid(BlockState state) => true;
}

using ConsolesForever.Blocks.Containers;

namespace ArcTwilightForest.Woods.Chests;

internal sealed class WoodChestBlock : ChestBlock
{
    internal WoodChestBlock(WoodSpecies wood, bool isTrapped) : base(isTrapped
        ? ChestBlockType.Left
        : ChestBlockType.Single)
    {
        Wood = wood;
        IsTrapped = isTrapped;
    }

    internal WoodSpecies Wood { get; }
    internal bool IsTrapped { get; }
}

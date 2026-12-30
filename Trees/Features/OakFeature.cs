using ArcTwilightForest.Trees.Shapes;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Trees.Features;

internal sealed class OakFeature : TwilightTreeFeature
{
    private const int ShortestTrunk = 4;
    private const int TrunkHeights = 3;
    private const int LeafRows = 4;

    private readonly TreeClearance _clearance;

    internal OakFeature(TreePalette palette, TreeClearance clearance, bool notifies) : base(palette, notifies)
    {
        _clearance = clearance;
    }

    internal float VineChance { get; init; }

    protected override bool Grow(TreePlacer tree, BlockPos origin)
    {
        int height = ShortestTrunk + tree.Random.NextInt(TrunkHeights);
        BlockState ground = tree.Level.GetBlockState(origin.Below());
        if (!TreeSpace.IsSoil(ground) || !HasRoom(tree.Level, origin, height, _clearance))
            return false;
        if (ground.GetBlock() == GameBlocks.Farmland)
            tree.Place(origin.Below(), GameBlocks.Dirt.DefaultBlockState);
        for (int y = 0; y < height; ++y)
            tree.PlaceLog(origin.Above(y));
        for (int row = 0; row < LeafRows; ++row)
            PlaceLeafRow(tree, origin.Above(height - row), row);
        TreeRoots.Living.Place(tree, origin);
        if (VineChance > 0.0f)
            HangingVines.Place(tree, VineChance);
        return true;
    }

    private static void PlaceLeafRow(TreePlacer tree, BlockPos center, int row)
    {
        int radius = 1 + row / 2;
        for (int x = -radius; x <= radius; ++x)
        {
            for (int z = -radius; z <= radius; ++z)
            {
                bool isCorner = x * x == radius * radius && z * z == radius * radius;
                if (!isCorner || tree.Random.NextBoolean() && row != 0)
                    tree.PlaceLeaf(center.Offset(x, 0, z));
            }
        }
    }
}

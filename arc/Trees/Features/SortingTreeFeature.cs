using ArcTwilightForest.MagicWood;
using ArcTwilightForest.Trees.Shapes;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Trees.Features;

internal sealed class SortingTreeFeature : TwilightTreeFeature
{
    private const int Height = 3;

    private static readonly TreeClearance s_clearance = new(1, 1, 1);
    private static readonly SpheroidFoliage s_foliage = new()
    {
        Width = 1.5f, Height = 2.25f, ExtraWidth = 1, Bias = 0.5f
    };

    internal SortingTreeFeature(TreePalette palette, bool notifies) : base(palette, notifies)
    {
    }

    protected override bool Grow(TreePlacer tree, BlockPos origin)
    {
        if (!TreeSpace.IsSoil(tree.Level.GetBlockState(origin.Below())) ||
            !HasRoom(tree.Level, origin, Height, s_clearance))
            return false;
        tree.Place(origin.Below(), GameBlocks.Dirt.DefaultBlockState);
        for (int y = 0; y < Height; ++y)
            tree.PlaceLog(origin.Above(y));
        s_foliage.Place(tree, origin.Above(Height));
        tree.PlaceCore(origin.Above(Height - 1), TwilightMagicWood.SortingCore);
        return true;
    }
}

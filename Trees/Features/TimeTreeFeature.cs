using ArcTwilightForest.MagicWood;
using ArcTwilightForest.Trees.Shapes;
using ConsolesForever.Core;

namespace ArcTwilightForest.Trees.Features;

internal sealed class TimeTreeFeature : TwilightTreeFeature
{
    private const int Height = 8;
    private const int Radius = 1;
    private const int ClearHeight = 14;

    private static readonly TreeClearance s_clearance = new(0, Radius, Radius);

    internal TimeTreeFeature(TreePalette palette, bool notifies) : base(palette, notifies)
    {
    }

    protected override bool Grow(TreePlacer tree, BlockPos origin)
    {
        if (!HasRoom(tree.Level, origin, ClearHeight, s_clearance) ||
            !TreeSpace.IsSoil(tree.Level.GetBlockState(origin.Below())))
            return false;
        new HollowTree(tree, origin, Height, Radius).BuildSmall();
        tree.PlaceCore(origin.Offset(-Radius, 2, 0), TwilightMagicWood.TimeCore);
        return true;
    }
}

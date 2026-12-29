using ArcTwilightForest.Terrain.Decoration;
using ArcTwilightForest.Trees;
using ArcTwilightForest.Trees.Features;
using ArcTwilightForest.Trees.Shapes;
using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Terrain.Features;

internal sealed class HollowStumpFeature : TwilightTreeFeature
{
    private const int Height = 6;

    internal HollowStumpFeature(TreePalette palette) : base(palette, false)
    {
    }

    protected override bool Grow(TreePlacer tree, BlockPos origin)
    {
        int radius = 2 + tree.Random.NextInt(2);
        if (!ForestSurface.IsClear(tree.Level, origin.Offset(-radius, 0, -radius), radius * 2, Height, radius * 2,
                false))
            return false;
        new HollowTree(tree, origin, Height, radius).BuildStump();
        return true;
    }
}

using ArcTwilightForest.Trees.Shapes;
using ConsolesForever.Core;

namespace ArcTwilightForest.Trees.Features;

internal sealed class LargeOakFeature : TwilightTreeFeature
{
    private readonly TreePalette _palette;

    internal LargeOakFeature(TreePalette palette, bool notifies) : base(palette, notifies) => _palette = palette;

    protected override bool Grow(TreePlacer tree, BlockPos origin)
    {
        if (!new LargeOakShape(_palette, DoBlockNotify).Place(tree.Level, tree.Random, origin))
            return false;
        TreeRoots.Living.Place(tree, origin);
        return true;
    }
}

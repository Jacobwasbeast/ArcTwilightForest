using System.Collections.Generic;
using ArcTwilightForest.Trees.Shapes;
using ConsolesForever.Core;

namespace ArcTwilightForest.Trees.Features;

internal class BranchingTreeFeature : TwilightTreeFeature
{
    internal BranchingTreeFeature(TreePalette palette, bool notifies) : base(palette, notifies)
    {
    }

    internal BranchingTrunk Trunk { get; init; }
    internal SpheroidFoliage Foliage { get; init; }
    internal TreeRoots Roots { get; init; }
    internal TreeClearance Clearance { get; init; }
    internal float VineChance { get; init; }
    internal int Fireflies { get; init; }

    protected override bool Grow(TreePlacer tree, BlockPos origin)
    {
        int height = Trunk.PickHeight(tree.Random);
        if (!HasRoom(tree.Level, origin, height, Clearance))
            return false;
        List<BlockPos> ends = Trunk.Place(tree, origin, height);
        foreach (BlockPos end in ends)
            Foliage.Place(tree, end);
        Roots.Place(tree, tree.Foot);
        TrunkBugs.PlaceFireflies(tree, Fireflies);
        if (VineChance > 0.0f)
            HangingVines.Place(tree, VineChance);
        return true;
    }
}

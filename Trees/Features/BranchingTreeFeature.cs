using System;
using System.Collections.Generic;
using ArcTwilightForest.Trees.Shapes;
using ConsolesForever.Blocks;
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
    internal int RareFireflies { get; init; }
    internal int JarRopes { get; init; }
    internal Func<Block> Core { get; init; }
    internal int CoreHeight { get; init; }

    protected override bool Grow(TreePlacer tree, BlockPos origin)
    {
        int height = Trunk.PickHeight(tree.Random);
        if (!HasRoom(tree.Level, origin, height, Clearance))
            return false;
        List<BlockPos> ends = Trunk.Place(tree, origin, height);
        if (Foliage != null)
        {
            foreach (BlockPos end in ends)
                Foliage.Place(tree, end);
        }

        Roots.Place(tree, tree.Foot);
        if (Core != null)
            tree.PlaceCore(tree.Foot.Above(CoreHeight), Core());
        TrunkBugs.PlaceFireflies(tree, Fireflies);
        if (RareFireflies > 0 && tree.Random.NextBoolean())
            TrunkBugs.PlaceFireflies(tree, RareFireflies);
        if (JarRopes > 0)
            HangingJars.Place(tree, JarRopes);
        if (VineChance > 0.0f)
            HangingVines.Place(tree, VineChance);
        return true;
    }
}

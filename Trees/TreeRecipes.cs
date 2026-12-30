using System;
using ArcTwilightForest.MagicWood;
using ArcTwilightForest.Trees.Features;
using ArcTwilightForest.Trees.Shapes;
using ArcTwilightForest.Woods;

namespace ArcTwilightForest.Trees;

internal static class TreeRecipes
{
    internal const int ForestOakHeight = 24;
    internal const int SavannaOakHeight = 16;
    private const int MangrovePlainRoots = 4;

    private static readonly TreeClearance s_canopyClearance = new(20, 0, 5);
    private static readonly TreeClearance s_branchClearance = new(4, 1, 1);

    private static readonly BranchingTrunk s_canopyTrunk = new()
    {
        BaseHeight = 20, ExtraHeight = 5, MoreHeight = 5, BranchDrop = 12, Branches = 3, ExtraBranches = 1,
        BranchLength = 10.0, BranchTurn = 0.3, BranchTilt = 0.2, CoversBase = true
    };

    private static readonly SpheroidFoliage s_canopyFoliage = new()
    {
        Width = MathF.Sqrt(17.0f), Height = 1.5f, Bias = -0.2f, Tufts = 24
    };

    internal static BranchingTreeFeature MakeCanopy(TreePalette palette, bool notifies)
    {
        return new BranchingTreeFeature(palette, notifies)
        {
            Trunk = s_canopyTrunk, Foliage = s_canopyFoliage, Roots = TreeRoots.Living,
            Clearance = s_canopyClearance, Fireflies = 2
        };
    }

    internal static BranchingTreeFeature MakeFireflyCanopy(TreePalette palette)
    {
        return new BranchingTreeFeature(palette, false)
        {
            Trunk = s_canopyTrunk, Foliage = s_canopyFoliage, Roots = TreeRoots.Living,
            Clearance = s_canopyClearance, Fireflies = 2, RareFireflies = 4, JarRopes = 2
        };
    }

    internal static BranchingTreeFeature MakeDeadCanopy(TreePalette palette)
    {
        return new BranchingTreeFeature(palette, false)
        {
            Trunk = s_canopyTrunk, Roots = TreeRoots.Living, Clearance = s_canopyClearance, Fireflies = 2
        };
    }

    internal static BranchingTreeFeature MakeMangrove(TreePalette palette, bool notifies)
    {
        return new BranchingTreeFeature(palette, notifies)
        {
            Trunk = new BranchingTrunk
            {
                BaseHeight = 7, ExtraHeight = 4, Rise = 4, BranchDrop = 6, ExtraBranches = 3,
                BranchLength = 6.0, BranchTurn = 0.3, BranchTilt = 0.25
            },
            Foliage = new SpheroidFoliage { Width = 2.5f, Height = 1.5f, ExtraWidth = 2, Bias = -0.25f, Tufts = 15 },
            Roots = new TreeRoots
            {
                Strands = 3, ExtraStrands = 1, Length = 12, PlainWeight = MangrovePlainRoots,
                Exposed = TwilightWoods.MangroveRoot
            },
            Clearance = s_branchClearance,
            VineChance = 0.125f
        };
    }

    internal static BranchingTreeFeature MakeTransformation(TreePalette palette, bool notifies)
    {
        return new BranchingTreeFeature(palette, notifies)
        {
            Trunk = new BranchingTrunk
            {
                BaseHeight = 6, ExtraHeight = 5, MoreHeight = 5, BranchDrop = 7, Branches = 3, ExtraBranches = 1,
                BranchLength = 10.0, BranchTurn = 0.3, BranchTilt = 0.2
            },
            Foliage = new SpheroidFoliage { Width = 4.5f, Height = 1.5f, ExtraWidth = 1, Bias = -0.25f },
            Roots = TreeRoots.Living,
            Clearance = s_branchClearance,
            Core = () => TwilightMagicWood.TransformationCore,
            CoreHeight = 3
        };
    }

    internal static DarkTreeFeature MakeDark(TreePalette palette, bool notifies)
    {
        return new DarkTreeFeature(palette, notifies)
        {
            Trunk = new BranchingTrunk
            {
                BaseHeight = 9, ExtraHeight = 1, MoreHeight = 1, BranchDrop = 6, Branches = 4,
                BranchLength = 8.0, BranchTurn = 0.23, BranchTilt = 0.23
            },
            Foliage = new SpheroidFoliage { Width = 4.5f, Height = 2.25f, ExtraWidth = 1, Bias = 0.45f, Tufts = 36 },
            Roots = TreeRoots.Living,
            Clearance = s_branchClearance
        };
    }
}

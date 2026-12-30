using System.Collections.Generic;
using ArcTwilightForest.Trees.Shapes;
using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Trees.Features;

internal sealed class MegaOakFeature : MegaTreeFeature
{
    private const int MoreHeights = 5;
    private const int FewestBranches = 12;
    private const int BranchCounts = 9;
    private const int CrownDepth = 10;
    private const int BranchLength = 5;
    private const float SmallestTilt = 0.15f;
    private const float ExtraTilt = 0.35f;
    private const float LeafRadius = 2.5f;

    private readonly int _shortest;

    internal MegaOakFeature(TreePalette palette, int shortest, bool notifies) : base(palette, notifies)
    {
        _shortest = shortest;
    }

    protected override int PickHeight(Random random)
    {
        return _shortest + random.NextInt(_shortest / 2) + random.NextInt(MoreHeights);
    }

    protected override void PlaceTrunk(TreePlacer tree, BlockPos origin, int height, List<BlockPos> ends)
    {
        PlaceThickTrunk(tree, origin, height);
        ends.Add(origin.Above(height));
    }

    protected override void PlaceBranches(TreePlacer tree, BlockPos origin, int height, List<BlockPos> ends)
    {
        int branches = FewestBranches + tree.Random.NextInt(BranchCounts);
        float turn = tree.Random.NextFloat();
        for (int i = 0; i < branches; ++i)
        {
            float tilt = SmallestTilt + tree.Random.NextFloat() * ExtraTilt;
            int start = height - CrownDepth + i / 2;
            BlockPos end = FindEnd(origin, start, BranchLength, turn, tilt, BranchLength);
            tree.DrawWood(origin.Above(start), end);
            tree.PlaceWoodAround(end);
            ends.Add(end);
            turn = NextTurn(tree.Random, turn);
        }
    }

    protected override void PlaceFoliage(TreePlacer tree, BlockPos end)
    {
        FoliageShapes.PlaceRoughBall(tree, end, LeafRadius);
    }
}

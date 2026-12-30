using System.Collections.Generic;
using ArcTwilightForest.Trees.Shapes;
using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Trees.Features;

internal sealed class MegaCanopyFeature : MegaTreeFeature
{
    private const int Shortest = 30;
    private const int TallOdds = 2;
    private const int TallerOdds = 3;
    private const int FewestBranches = 6;
    private const int BranchCounts = 3;
    private const int CrownDepth = 15;
    private const int BranchLength = 15;
    private const int BranchLengths = 4;
    private const double BranchTilt = 0.25;
    private const int Spread = 12;
    private const int StraightTwigs = 4;
    private const int ForkDistance = 5;

    internal MegaCanopyFeature(TreePalette palette, bool notifies) : base(palette, notifies)
    {
    }

    protected override int PickHeight(Random random)
    {
        int height = Shortest;
        if (random.NextInt(TallOdds) != 0)
            return height;
        height += random.NextInt(height / 2);
        return random.NextInt(TallerOdds) == 0 ? height + random.NextInt(height / 4) : height;
    }

    protected override void PlaceTrunk(TreePlacer tree, BlockPos origin, int height, List<BlockPos> ends)
    {
        PlaceThickTrunk(tree, origin, height + 1);
        ends.Add(PickCorner(tree.Random, origin.Above(height)));
    }

    protected override void PlaceBranches(TreePlacer tree, BlockPos origin, int height, List<BlockPos> ends)
    {
        int branches = FewestBranches + tree.Random.NextInt(BranchCounts);
        float turn = tree.Random.NextFloat();
        int start = height - CrownDepth;
        for (int i = 0; i < branches; ++i)
        {
            BlockPos trunk = PickCorner(tree.Random, origin);
            int length = BranchLength + tree.Random.NextInt(BranchLengths);
            BlockPos end = FindEnd(trunk, start, length, turn, BranchTilt, Spread);
            tree.DrawWood(trunk.Above(start), end);
            tree.DrawWood(trunk.Above(start - 1), end.Below());
            ends.Add(end);
            start -= 1 + tree.Random.NextInt(2);
            turn = NextTurn(tree.Random, turn);
        }
    }

    protected override void PlaceFoliage(TreePlacer tree, BlockPos end)
    {
        tree.PlaceWood(end);
        foreach (Direction direction in DirectionPlane.Horizontal.Iterator())
            PlaceTwigs(tree, end, direction);
        FoliageShapes.PlaceDisc(tree, end.Above(2), 3.0f);
        FoliageShapes.PlaceDisc(tree, end.Above(), 6.0f);
        FoliageShapes.PlaceDisc(tree, end, 8.0f);
        FoliageShapes.PlaceDisc(tree, end.Below(), 7.0f);
        FoliageShapes.PlaceDisc(tree, end.Below(2), 4.5f);
    }

    private static void PlaceTwigs(TreePlacer tree, BlockPos end, Direction direction)
    {
        Direction right = direction.GetClockWise();
        for (int i = 1; i <= StraightTwigs; ++i)
        {
            tree.PlaceWood(end.Relative(direction, i));
            if (i > 1)
                tree.PlaceWood(end.Relative(direction, i).Relative(right, i - 1));
        }

        BlockPos fork = end.Relative(direction, ForkDistance);
        tree.PlaceWood(fork.Relative(right));
        tree.PlaceWood(fork.Relative(right.GetOpposite()));
    }

    private static BlockPos PickCorner(Random random, BlockPos pos)
    {
        return pos.Offset(random.NextInt(2), 0, random.NextInt(2));
    }
}

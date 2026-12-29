using System.Collections.Generic;
using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Trees.Shapes;

internal sealed class BranchingTrunk
{
    internal int BaseHeight { get; init; }
    internal int ExtraHeight { get; init; }
    internal int MoreHeight { get; init; }
    internal int Rise { get; init; }
    internal int BranchDrop { get; init; }
    internal int Branches { get; init; }
    internal int ExtraBranches { get; init; }
    internal double BranchLength { get; init; }
    internal double BranchTurn { get; init; }
    internal double BranchTilt { get; init; }
    internal bool CoversBase { get; init; }

    internal int PickHeight(Random random)
    {
        return BaseHeight + random.NextInt(ExtraHeight + 1) + random.NextInt(MoreHeight + 1);
    }

    internal List<BlockPos> Place(TreePlacer tree, BlockPos origin, int height)
    {
        BlockPos foot = origin.Above(Rise);
        if (CoversBase)
            CoverBase(tree, foot);
        for (int y = 0; y <= height; ++y)
        {
            if (tree.PlaceLog(foot.Above(y)))
                continue;
            height = y;
            break;
        }

        var ends = new List<BlockPos> { foot.Above(height) };
        int branches = Branches + tree.Random.NextInt(ExtraBranches + 1);
        double turn = tree.Random.NextFloat();
        for (int i = 0; i < branches; ++i)
        {
            BlockPos start = foot.Above(height - BranchDrop + i);
            BlockPos end = TreeAngle.Translate(start, BranchLength, BranchTurn * i + turn, BranchTilt);
            tree.DrawWood(start, end);
            tree.PlaceWoodAround(end);
            ends.Add(end);
        }

        return ends;
    }

    private static void CoverBase(TreePlacer tree, BlockPos foot)
    {
        BlockPos below = foot.Below();
        foreach (Direction direction in DirectionPlane.Horizontal.Iterator())
        {
            if (!TreeSpace.IsOpen(tree.Level.GetBlockState(below.Relative(direction))))
                continue;
            tree.ForceLog(below);
            return;
        }
    }
}

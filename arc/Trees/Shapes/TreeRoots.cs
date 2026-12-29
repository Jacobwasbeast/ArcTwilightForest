using ArcTwilightForest.Woods;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcTwilightForest.Trees.Shapes;

internal sealed class TreeRoots
{
    private const double StrandTurn = 0.3;
    private const double StrandTilt = 0.8;

    internal static TreeRoots Living { get; } = new()
    {
        Strands = 3, ExtraStrands = 1, Length = 5, PlainWeight = 6
    };

    internal int Strands { get; init; }
    internal int ExtraStrands { get; init; }
    internal int Length { get; init; }
    internal int PlainWeight { get; init; }
    internal Block Exposed { get; init; }

    internal void Place(TreePlacer tree, BlockPos foot)
    {
        int strands = Strands + tree.Random.NextInt(ExtraStrands + 1);
        double turn = tree.Random.NextFloat();
        for (int i = 0; i < strands; ++i)
        {
            BlockPos end = TreeAngle.Translate(foot.Below(i + 2), Length, StrandTurn * i + turn, StrandTilt);
            Trace(tree, new VoxelLine(foot.Below(), end));
        }
    }

    internal static bool PlaceBuried(TreePlacer tree, BlockPos pos, BlockState root)
    {
        if (!TreeSpace.CanRootGrowIn(tree.Level, pos))
            return false;
        tree.Place(pos, root);
        return true;
    }

    internal static void PlaceStrand(TreePlacer tree, BlockPos foot, double turn, int index)
    {
        BlockState root = TwilightWoods.Root.DefaultBlockState;
        var line = new VoxelLine(foot.Below(),
            TreeAngle.Translate(foot.Below(index + 2), Living.Length, StrandTurn * index + turn, StrandTilt));
        while (line.MoveNext())
        {
            if (!PlaceBuried(tree, line.Current, root))
                return;
        }
    }

    private void Trace(TreePlacer tree, VoxelLine line)
    {
        bool isBuried = Exposed == null;
        while (line.MoveNext())
        {
            BlockPos pos = line.Current;
            if (TreeSpace.IsSkippedByRoots(tree.Level.GetBlockState(pos)))
                continue;
            isBuried = isBuried || !TreeSpace.HasOpenSideOrTop(tree.Level, pos);
            if (!isBuried)
            {
                if (!TreeSpace.IsGround(tree.Level.GetBlockState(pos)))
                    return;
                tree.Place(pos, Exposed.DefaultBlockState);
            }
            else if (!PlaceBuried(tree, pos, PickRoot(tree)))
            {
                return;
            }
        }
    }

    private BlockState PickRoot(TreePlacer tree)
    {
        Block root = tree.Random.NextInt(PlainWeight + 1) < PlainWeight ? TwilightWoods.Root : TwilightWoods.Liveroot;
        return root.DefaultBlockState;
    }
}

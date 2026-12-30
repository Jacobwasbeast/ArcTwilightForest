using System;
using ArcTwilightForest.Woods;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Trees.Shapes;

internal sealed class HollowTree
{
    private const int StumpDepth = 4;
    private const int DungeonOdds = 8;
    private const double SmallestBranch = 2.0;

    private readonly TreePlacer _tree;
    private readonly BlockPos _origin;
    private readonly int _height;
    private readonly int _radius;

    internal HollowTree(TreePlacer tree, BlockPos origin, int height, int radius)
    {
        _tree = tree;
        _origin = origin;
        _height = height;
        _radius = radius;
    }

    private Random Random => _tree.Random;

    internal void Build()
    {
        PlaceTrunk();
        TrunkBugs.PlaceAround(_tree, _origin, _height, _radius);
        PlaceLowBranches();
        PlaceCrown();
        PlaceRootRing(4, 2, 6, 0.75, PickFullRing(3));
        PlaceRootRing(2, 2, 8, 0.9, PickFullRing(3));
    }

    internal static int GetCrownReach(int radius) => radius * 4 + 4;

    internal void BuildSmall()
    {
        PlaceRootRing(1, 0, 12, 0.75, PickRing(3));
        PlaceRootRing(1, 2, 18, 0.9, PickRing(3));
        PlaceTrunk();
        PlaceRing(_height - 4, 4, 0.35, PickRing(1), PlaceBranch);
        PlaceRing(_height - 2, 4, 0.28, PickRing(1), PlaceBranch);
        PlaceRing(_height, 4, 0.15, PickRing(2), PlaceTwig);
        PlaceRing(_height, 2, 0.05, PickRing(1), PlaceTwig);
    }

    internal void BuildStump()
    {
        PlaceStump();
        PlaceRootRing(3, 2, 6, 0.75, PickRing(3));
        PlaceRootRing(1, 2, 8, 0.9, PickRing(3));
    }

    private void PlaceStump()
    {
        int hollow = _radius / 2;
        for (int x = -_radius; x <= _radius; ++x)
        {
            for (int z = -_radius; z <= _radius; ++z)
            {
                int far = Math.Max(Math.Abs(x), Math.Abs(z));
                int near = Math.Min(Math.Abs(x), Math.Abs(z));
                BlockPos column = _origin.Offset(x, 0, z);
                if (far + near / 2 > _radius)
                    continue;
                PlaceStumpBase(column, far + near / 2 > hollow);
                int height = 2 + Random.NextInt(3) + Random.NextInt(2);
                for (int y = 0; y <= height && far + near / 2 > hollow; ++y)
                    _tree.PlaceLog(column.Above(y));
            }
        }
    }

    private void PlaceStumpBase(BlockPos column, bool isShell)
    {
        for (int y = 1; y <= StumpDepth; ++y)
        {
            BlockPos pos = column.Below(y);
            if (!TreeSpace.HasAirAround(_tree.Level, pos))
                TreeRoots.PlaceBuried(_tree, pos, TwilightWoods.Root.DefaultBlockState);
            else if (isShell)
                _tree.ForceLog(pos);
            else
                _tree.ReplaceWithWood(pos);
        }
    }

    private void PlaceTrunk()
    {
        int hollow = _radius / 2;
        Direction ladder = DirectionPlane.Horizontal.GetRandomDirection(Random);
        for (int x = -_radius; x <= _radius; ++x)
        {
            for (int z = -_radius; z <= _radius; ++z)
            {
                int distance = Math.Max(Math.Abs(x), Math.Abs(z)) + Math.Min(Math.Abs(x), Math.Abs(z)) / 2;
                BlockPos column = _origin.Offset(x, 0, z);
                if (distance > _radius || !_tree.Covers(column))
                    continue;
                if (distance > hollow)
                    PlaceShell(column);
                FillBelow(column);
                if (distance == hollow && x * ladder.StepX + z * ladder.StepZ == hollow)
                    HangLadder(column, ladder);
            }
        }
    }

    private void PlaceShell(BlockPos column)
    {
        for (int y = 0; y <= _height; ++y)
            _tree.ReplaceWithLog(column.Above(y));
    }

    private void FillBelow(BlockPos column)
    {
        for (BlockPos pos = column.Below(); pos.Y > 0 && TreeSpace.IsOpen(_tree.Level.GetBlockState(pos));
             pos = pos.Below())
            _tree.ForceLog(pos);
    }

    private void HangLadder(BlockPos column, Direction support)
    {
        for (int y = _height; y >= 0 && _tree.Level.IsEmptyBlock(column.Above(y)); --y)
            _tree.Place(column.Above(y), HangingVines.FacingTo(support));
    }

    private void PlaceLowBranches()
    {
        int branches = 4 + Random.NextInt(3);
        for (int i = 0; i < branches; ++i)
        {
            int height = (int)(_height * Random.NextDouble() * 0.9) + _height / 10;
            double turn = Random.NextDouble();
            PlaceTwig(new TreeLimb(FindStart(height, turn), 4.0, turn, 0.35));
        }
    }

    private void PlaceCrown()
    {
        int reach = GetCrownReach(_radius);
        int fewest = _radius + 2;
        PlaceRing(_height - reach, reach, 0.35, PickFullRing(fewest), PlaceLargeBranch);
        PlaceRing(_height - reach / 2, reach, 0.28, PickFullRing(fewest), PlaceBranch);
        PlaceRing(_height, reach, 0.15, PickFullRing(2), PlaceLargeBranch);
        PlaceRing(_height, reach / 2, 0.05, PickFullRing(fewest), PlaceBranch);
    }

    private LimbRing PickRing(int fewest)
    {
        int limbs = fewest + 1 + Random.NextInt(2);
        return new LimbRing(limbs, limbs);
    }

    private LimbRing PickFullRing(int fewest)
    {
        int directions = fewest + Random.NextInt(3);
        return new LimbRing(directions, directions + 1);
    }

    private void PlaceRing(int height, int length, double tilt, LimbRing ring, Action<TreeLimb> place)
    {
        double turn = Random.NextDouble();
        for (int i = 0; i < ring.Limbs; ++i)
        {
            double limbTurn = turn + (double)i / ring.Directions;
            place(new TreeLimb(FindStart(height, limbTurn), length, limbTurn, tilt));
        }
    }

    private void PlaceRootRing(int height, int spread, int length, double tilt, LimbRing ring)
    {
        double turn = Random.NextDouble();
        for (int i = 0; i < ring.Limbs; ++i)
        {
            double rootTurn = turn + (double)i / ring.Directions;
            int start = spread == 0 ? height : height - spread + Random.NextInt(2 * spread);
            var root = new TreeLimb(FindStart(start, rootTurn), length, rootTurn, tilt);
            PlaceRootLine(root.Start, root.End);
            PlaceRootLine(root.Start.Below(), root.End.Below());
        }
    }

    private void PlaceRootLine(BlockPos from, BlockPos to)
    {
        var line = new VoxelLine(from, to);
        while (line.MoveNext())
        {
            BlockPos pos = line.Current;
            if (!_tree.Covers(pos) || TreeSpace.IsLog(_tree.Level.GetBlockState(pos)))
                continue;
            if (IsExposed(pos))
                _tree.ReplaceWithWood(pos);
            else
                _tree.ReplaceWithRoot(pos);
        }
    }

    private bool IsExposed(BlockPos pos)
    {
        return TreeSpace.HasOpenSideOrTop(_tree.Level, pos) ||
               TreeSpace.IsOpen(_tree.Level.GetBlockState(pos.Below()));
    }

    private void PlaceLargeBranch(TreeLimb limb)
    {
        ReplaceLine(limb.Start, limb.End);
        ReplaceLine(limb.Start.Offset(1, 1, 0), limb.End);
        ReplaceLine(limb.Start.Offset(1, -1, 0), limb.End);
        ReplaceLine(limb.Start.Offset(0, 1, 1), limb.End);
        ReplaceLine(limb.Start.Offset(0, -1, 1), limb.End);
        int shoots = 2 + Random.NextInt(2);
        for (int i = 0; i < shoots; ++i)
        {
            double part = 0.25 + Random.NextFloat() * 0.25;
            PlaceShoot(limb, part, Alternate(i, Random.NextFloat() * 0.25));
        }

        bool hidesDungeon = Random.NextInt(DungeonOdds) == 0;
        if (!hidesDungeon)
            BranchBlob.PlaceLeaves(_tree, limb.End, 3);
        int branches = 1 + Random.NextInt((int)(limb.Length / 6.0)) + (int)(limb.Length / 8.0);
        for (int i = 0; i < branches; ++i)
        {
            double part = 0.3 + Random.NextDouble() * 0.3;
            double turn = Alternate(i, Random.NextDouble() * 0.225);
            PlaceBranch(new TreeLimb(limb.At(part), limb.Length * 0.6, limb.Turn + turn, limb.Tilt));
        }

        if (hidesDungeon)
            LeafDungeon.Place(_tree, limb.End);
    }

    private void PlaceBranch(TreeLimb limb)
    {
        ReplaceLine(limb.Start, limb.End);
        ReplaceLine(limb.Start.Above(), limb.End);
        int most = (int)(limb.Length / 5.0);
        int shoots = Math.Min(1 + Random.NextInt(3), most);
        for (int i = 0; i < shoots; ++i)
            PlaceShoot(limb, 0.2 + Random.NextDouble() * 0.8, 0.8 / shoots * i - 0.4);
        int blobs = Math.Min(1 + Random.NextInt(3), most);
        for (int i = 0; i < blobs; ++i)
        {
            double part = 0.2 + Random.NextFloat() * 0.6;
            BranchBlob.PlaceLeaves(_tree, limb.At(part), 2 + Random.NextInt(2));
        }

        BranchBlob.PlaceLeaves(_tree, limb.End, 3);
    }

    private void PlaceShoot(TreeLimb limb, double part, double turn)
    {
        double length = Math.Max(limb.Length * 0.3, SmallestBranch);
        PlaceSmallBranch(new TreeLimb(limb.At(part), length, limb.Turn + turn, limb.Tilt), 2);
    }

    private void PlaceTwig(TreeLimb limb) => PlaceSmallBranch(limb, 1 + Random.NextInt(2));

    private void PlaceSmallBranch(TreeLimb limb, int leafRadius)
    {
        ReplaceLine(limb.Start, limb.End);
        BranchBlob.PlaceLeaves(_tree, limb.End, leafRadius);
    }

    private void ReplaceLine(BlockPos from, BlockPos to)
    {
        var line = new VoxelLine(from, to);
        while (line.MoveNext())
            _tree.ReplaceWithWood(line.Current);
    }

    private BlockPos FindStart(int height, double turn)
    {
        return TreeAngle.Translate(_origin.Above(height), _radius, turn, TreeAngle.Level);
    }

    private static double Alternate(int index, double value) => (index & 1) == 0 ? value : -value;
}

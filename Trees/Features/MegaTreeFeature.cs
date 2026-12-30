using System;
using System.Collections.Generic;
using ArcTwilightForest.Trees.Shapes;
using ArcTwilightForest.Woods;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Trees.Features;

internal abstract class MegaTreeFeature : TwilightTreeFeature
{
    private const float LargestTurn = 0.4f;
    private const int MostRoots = 2;

    protected MegaTreeFeature(TreePalette palette, bool notifies) : base(palette, notifies)
    {
    }

    protected override bool Grow(TreePlacer tree, BlockPos origin)
    {
        int height = PickHeight(tree.Random);
        if (origin.Y + height > Level.MaxBuildHeight || !TreeSpace.IsSoil(tree.Level.GetBlockState(origin.Below())))
            return false;
        var ends = new List<BlockPos>();
        PlaceTrunk(tree, origin, height, ends);
        PlaceBranches(tree, origin, height, ends);
        foreach (BlockPos end in ends)
            PlaceFoliage(tree, end);
        PlaceRoots(tree, origin);
        PlaceRoots(tree, origin.East());
        PlaceRoots(tree, origin.South());
        PlaceRoots(tree, origin.East().South());
        return true;
    }

    protected abstract int PickHeight(Random random);

    protected abstract void PlaceTrunk(TreePlacer tree, BlockPos origin, int height, List<BlockPos> ends);

    protected abstract void PlaceBranches(TreePlacer tree, BlockPos origin, int height, List<BlockPos> ends);

    protected abstract void PlaceFoliage(TreePlacer tree, BlockPos end);

    protected static void PlaceThickTrunk(TreePlacer tree, BlockPos origin, int height)
    {
        for (int y = 0; y < height; ++y)
        {
            tree.PlaceLog(origin.Offset(0, y, 0));
            tree.PlaceLog(origin.Offset(1, y, 0));
            tree.PlaceLog(origin.Offset(0, y, 1));
            tree.PlaceLog(origin.Offset(1, y, 1));
        }
    }

    protected static BlockPos FindEnd(BlockPos trunk, int height, double length, double turn, double tilt, int limit)
    {
        BlockPos end = TreeAngle.Translate(trunk.Above(height), length, turn, tilt);
        return new BlockPos(Math.Clamp(end.X, trunk.X - limit, trunk.X + limit), end.Y,
            Math.Clamp(end.Z, trunk.Z - limit, trunk.Z + limit));
    }

    protected static float NextTurn(Random random, float turn)
    {
        turn += random.NextFloat() * LargestTurn;
        return turn > 1.0f ? turn - 1.0f : turn;
    }

    private static void PlaceRoots(TreePlacer tree, BlockPos foot)
    {
        if (TreeSpace.HasAirAround(tree.Level, foot.Below()))
            tree.PlaceLog(foot.Below());
        else
            TreeRoots.PlaceBuried(tree, foot.Below(), TwilightWoods.Root.DefaultBlockState);
        int strands = 1 + tree.Random.NextInt(MostRoots);
        double turn = tree.Random.NextFloat();
        for (int i = 0; i < strands; ++i)
            TreeRoots.PlaceStrand(tree, foot, turn, i);
    }
}

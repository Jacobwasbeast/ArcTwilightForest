using System;
using ArcTwilightForest.Terrain.Decoration;
using ArcTwilightForest.Thorns;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Terrain.Features;

internal sealed class ThornFeature : Feature
{
    private const int Spread = 7;
    private const int BranchOdds = 3;
    private const int LeafOdds = 3;
    private const int RoseOdds = 50;
    private const int LongEnough = 3;
    private const int HighestTop = TerrainHeights.SeaLevel + 150;

    internal ThornFeature() : base(false)
    {
    }

    public override bool Place(Level level, Random random, BlockPos origin)
    {
        int length = 2 + random.NextInt(4);
        int most = 2 + random.NextInt(4) + random.NextInt(4) + random.NextInt(4);
        if (Math.Max(level.GetHeightmapHeight(origin.X, origin.Z), origin.Y + length) <= HighestTop)
            Grow(level, random, origin, origin, length, Direction.UP, most);
        return true;
    }

    private static void Grow(Level level, Random random, BlockPos origin, BlockPos start, int length,
        Direction direction, int most)
    {
        BlockState thorns = TwilightThorns.BrownThorns.DefaultBlockState
            .SetValue(RotatedPillarBlock.RotatedPillarBlockAxisProperty, direction.Axis);
        for (int i = 0; i < length; ++i)
        {
            BlockPos pos = start.Relative(direction, i);
            if (Math.Abs(pos.X - origin.X) >= Spread || Math.Abs(pos.Z - origin.Z) >= Spread || !IsFree(level, pos))
                return;
            ForestEdits.Set(level, pos, thorns);
        }

        PlaceTip(level, random, start.Relative(direction, length), direction);
        if (most > 1)
            Branch(level, random, origin, start.Relative(direction, length - 1), most);
        if (length > LongEnough && random.NextInt(BranchOdds) == 0)
            Branch(level, random, origin, start.Relative(direction, random.NextInt(length)), most);
        if (length <= LongEnough || random.NextInt(LeafOdds) != 0)
            return;
        BlockPos leaf = start.Relative(direction, random.NextInt(length)).Relative(PickDirection(random));
        if (level.IsEmptyBlock(leaf))
            ForestEdits.Set(level, leaf, TwilightThorns.Leaves.DefaultBlockState);
    }

    private static void Branch(Level level, Random random, BlockPos origin, BlockPos from, int most)
    {
        Direction direction = PickDirection(random);
        Grow(level, random, origin, from.Relative(direction), 1 + random.NextInt(most), direction, most - 1);
    }

    private static void PlaceTip(Level level, Random random, BlockPos pos, Direction direction)
    {
        if (random.NextInt(LeafOdds) != 0 || !level.IsEmptyBlock(pos))
            return;
        bool isRose = random.NextInt(RoseOdds) == 0;
        ForestEdits.Set(level, pos, isRose
            ? TwilightThorns.Rose.DefaultBlockState.SetValue(DirectionalBlock.Facing, direction)
            : TwilightThorns.Leaves.DefaultBlockState);
    }

    private static Direction PickDirection(Random random) => Direction.Values[random.NextInt(Direction.Values.Count)];

    private static bool IsFree(Level level, BlockPos pos)
    {
        Material material = level.GetBlockState(pos).GetMaterial();
        return material == Material.Air || material == Material.Leaves;
    }
}

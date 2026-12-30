using System;
using Arc.Api.Tags;
using ArcTwilightForest.Bushes;
using ArcTwilightForest.Terrain.Decoration;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Terrain.Features;

internal sealed class BerryBushFeature : Feature
{
    private const int Ripe = 3;
    private const int Grown = 2;
    private const int Ages = 4;
    private const float RipeChance = 0.2f;
    private const float SnowTemperature = 0.15f;

    private static readonly Tag<Block> s_ground = Find("tf_berry_bushes_survive");
    private static readonly Tag<Block> s_space = Find("tf_berry_bushes_replace");

    private readonly Block _bush;

    internal BerryBushFeature(Block bush) : base(false) => _bush = bush;

    public override bool Place(Level level, Random random, BlockPos origin)
    {
        if (!s_ground.Contains(level.GetBlock(origin.Below())))
            return false;
        int size = random.NextInt(10);
        if (size == 0)
            PlaceLarge(level, random, origin);
        else if (size < 3)
            PlaceMedium(level, random, origin);
        else if (size < 7)
            PlaceSmall(level, random, origin);
        else
            PlaceBush(level, origin, random.NextInt(Ages));
        return true;
    }

    private void PlaceLarge(Level level, Random random, BlockPos origin)
    {
        PlaceLayer(level, random, origin.Below(2), 1, 2);
        PlaceLayer(level, random, origin.Below(), 2, 3);
        PlaceLayer(level, random, origin, 2, 3);
        PlaceLayer(level, random, origin.Above(), 1, 2);
    }

    private void PlaceLayer(Level level, Random random, BlockPos center, int radius, int reach)
    {
        for (int x = -radius; x <= radius; ++x)
        {
            for (int z = -radius; z <= radius; ++z)
            {
                if (Math.Abs(x) + Math.Abs(z) <= reach)
                    PlaceBush(level, center.Offset(x, 0, z), PickAge(random));
            }
        }
    }

    private void PlaceMedium(Level level, Random random, BlockPos origin)
    {
        for (int y = -1; y <= 2; ++y)
        {
            int radius = Math.Min(2 - y, 2);
            for (int x = -radius; x <= radius; ++x)
            {
                for (int z = -radius; z <= radius; ++z)
                {
                    if (Math.Abs(x) + Math.Abs(z) < 2 * radius || random.NextBoolean())
                        PlaceBush(level, origin.Offset(x, y, z), PickAge(random));
                }
            }
        }
    }

    private void PlaceSmall(Level level, Random random, BlockPos origin)
    {
        PlaceBush(level, origin, PickAge(random));
        foreach (Direction side in DirectionPlane.Horizontal.Iterator())
        {
            for (int y = -1; y <= 0; ++y)
            {
                if (random.NextBoolean())
                    PlaceBush(level, origin.Relative(side).Above(y), random.NextInt(Ages));
            }
        }
    }

    private void PlaceBush(Level level, BlockPos pos, int age)
    {
        BlockState old = level.GetBlockState(pos);
        Block below = level.GetBlock(pos.Below());
        if (!s_space.Contains(old.GetBlock()) || old.GetMaterial().IsLiquid() ||
            age < Grown && !s_ground.Contains(below))
            return;
        bool isSnowy = level.GetBiome(pos).GetTemperature(pos) < SnowTemperature;
        BlockState bush = _bush.DefaultBlockState.SetValue(BushBlock.Age, age);
        if (isSnowy && below != _bush)
            bush = bush.SetValue(BushSnow.Layers, 1);
        ForestEdits.Set(level, pos, bush);
        if (isSnowy && age >= Grown)
            ForestEdits.Set(level, pos.Above(), GameBlocks.Snow.DefaultBlockState);
    }

    private static int PickAge(Random random) => random.NextFloat() < RipeChance ? Ripe : Grown;

    private static Tag<Block> Find(string name) => TagRegistry.Block(TwilightRegistry.Id(name));
}

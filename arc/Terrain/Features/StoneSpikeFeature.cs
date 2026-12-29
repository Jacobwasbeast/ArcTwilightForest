using System;
using Arc.Api.Tags;
using ArcTwilightForest.Terrain.Decoration;
using ArcTwilightForest.Trees;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Terrain.Features;

internal sealed class StoneSpikeFeature : Feature
{
    private const int Shortest = 2;
    private const int Longest = 11;
    private const int Clearance = 4;
    private const float Slimness = 4.5f;

    private static readonly Tag<Block> s_ground = TagRegistry.Block(TwilightRegistry.Id("supports_stalagmites"));

    internal StoneSpikeFeature() : base(false)
    {
    }

    public override bool Place(Level level, Random random, BlockPos origin)
    {
        int length = Shortest + random.NextInt(Longest - Shortest + 1);
        int room = 0;
        while (room < length + Clearance && TreeSpace.IsGround(level.GetBlockState(origin.Above(room))))
            ++room;
        length = Math.Min(length, room);
        BlockState ground = level.GetBlockState(origin.Below(2));
        bool isFirm = s_ground.Contains(ground.GetBlock()) || TreeSpace.IsGround(ground) && ground.IsSolidRender();
        if (length < Shortest || !isFirm)
            return false;
        int radius = (int)(length / Slimness);
        for (int x = -radius; x <= radius; ++x)
        {
            for (int z = -radius; z <= radius; ++z)
            {
                int distance = (int)(Math.Max(Math.Abs(x), Math.Abs(z)) + Math.Min(Math.Abs(x), Math.Abs(z)) * 0.5f);
                int height = distance == 0 ? length : random.NextInt((int)(length / (distance + 0.25f)));
                PlaceColumn(level, origin.Offset(x, -1, z), height);
            }
        }

        return true;
    }

    private static void PlaceColumn(Level level, BlockPos foot, int height)
    {
        for (int y = 0; y <= height; ++y)
        {
            if (TreeSpace.IsGround(level.GetBlockState(foot.Above(y))))
                ForestEdits.Set(level, foot.Above(y), GameBlocks.Stone.DefaultBlockState);
        }
    }
}

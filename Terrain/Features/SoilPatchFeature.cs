using System;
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

internal sealed class SoilPatchFeature : Feature
{
    private readonly BlockState _soil;
    private readonly Block[] _targets;

    internal SoilPatchFeature(Block soil, params Block[] targets) : base(false)
    {
        _soil = soil.DefaultBlockState;
        _targets = targets;
    }

    internal int Smallest { get; init; }
    internal int Largest { get; init; }
    internal int Depth { get; init; }

    public override bool Place(Level level, Random random, BlockPos origin)
    {
        int radius = Smallest + random.NextInt(Largest - Smallest + 1);
        for (int x = -radius; x <= radius; ++x)
        {
            for (int z = -radius; z <= radius; ++z)
            {
                for (int y = -Depth; y <= Depth && x * x + z * z <= radius * radius; ++y)
                {
                    BlockPos pos = origin.Offset(x, y, z);
                    if (Array.IndexOf(_targets, level.GetBlock(pos)) >= 0 &&
                        TreeSpace.IsOpen(level.GetBlockState(pos.Above())))
                        ForestEdits.Set(level, pos, _soil);
                }
            }
        }

        return true;
    }
}

using System;
using System.Collections.Generic;
using Arc.Api.Tags;
using Arc.Api.Util;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Reactor;

internal static class ReactorBlast
{
    private const int FuzzRange = 8;
    private const int OreChance = 8;
    private const int FireRate = 3;

    private static readonly Tag<Block> s_immune =
        TagRegistry.Block(new Identifier(TwilightForestMod.Id + ":carminite_reactor_immune"));
    private static readonly Tag<Block> s_ores =
        TagRegistry.Block(new Identifier(TwilightForestMod.Id + ":carminite_reactor_ores"));

    internal static void Fill(Level level, BlockPos center, int radius, Block block, int fuzz)
    {
        Spread(level, center, radius, block, fuzz, false);
    }

    internal static void Scorch(Level level, BlockPos center, int radius, int fuzz)
    {
        Spread(level, center, radius, GameBlocks.Air, fuzz, true);
    }

    internal static bool IsImmune(Level level, BlockPos pos, BlockState state)
    {
        return s_immune.Contains(state.GetBlock()) || state.GetDestroySpeed(level, pos) == -1.0f;
    }

    private static void Spread(Level level, BlockPos center, int radius, Block block, int fuzz, bool scorches)
    {
        for (int x = 0; x <= radius; ++x)
        {
            int octant = (fuzz + x) % FuzzRange;
            for (int y = 0; y <= radius; ++y)
            {
                for (int z = 0; z <= radius; ++z)
                {
                    if (x + y + z == 0 || Measure(x, y, z) != radius)
                        continue;
                    BlockPos pos = center.Offset((octant & 2) == 0 ? x : -x, (octant & 4) == 0 ? y : -y,
                        (octant & 1) == 0 ? z : -z);
                    Transform(level, pos, block, (fuzz + y) % FuzzRange, scorches);
                }
            }
        }
    }

    private static int Measure(int x, int y, int z)
    {
        int longest = Math.Max(x, Math.Max(y, z));
        int shortest = Math.Min(x, Math.Min(y, z));
        int middle = x + y + z - longest - shortest;
        return longest + (int)(middle * 0.5 + shortest * 0.25);
    }

    private static void Transform(Level level, BlockPos pos, Block block, int fuzz, bool scorches)
    {
        BlockState state = level.GetBlockState(pos);
        bool isEmpty = state.GetMaterial() == Material.Air;
        if (!isEmpty && IsImmune(level, pos, state))
            return;
        if (fuzz == 0 && !isEmpty)
            level.LevelEvent(LevelEvent.ParticlesDestroyBlock, pos, Block.GetStateId(state));
        if (!scorches || isEmpty)
        {
            level.SetBlockAndUpdate(pos, block.DefaultBlockState);
            return;
        }

        level.SetBlockAndUpdate(pos, PickRock(level).DefaultBlockState);
        if (fuzz % FireRate == 0 && level.IsEmptyBlock(pos.Above()))
            level.SetBlockAndUpdate(pos.Above(), GameBlocks.Fire.DefaultBlockState);
    }

    private static Block PickRock(Level level)
    {
        List<Block> ores = s_ores.Values();
        return ores.Count > 0 && level.Random.NextInt(OreChance) == 0
            ? ores[level.Random.NextInt(ores.Count)]
            : GameBlocks.Netherrack;
    }
}

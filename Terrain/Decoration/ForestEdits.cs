using System.Collections.Generic;
using ArcTwilightForest.Trees;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Chunks;

namespace ArcTwilightForest.Terrain.Decoration;

internal static class ForestEdits
{
    private const int ChunkMask = 15;

    internal static void Set(Level level, BlockPos pos, BlockState state, int flags = Block.UpdateClients)
    {
        if (level.HasChunkAt(pos))
            ChunkEdits.Set(level, pos, state, flags);
        else if (level.Dimension is TwilightDimension && !level.IsClientSide && pos.Y is > 0 and < Level.MaxBuildHeight)
            SpilledBlocks.Get(level).Add(pos, state);
    }

    internal static void Finish(Level level, ChunkPrimer primer, int chunkX, int chunkZ)
    {
        if (!SpilledBlocks.Get(level).Take(chunkX, chunkZ, out Dictionary<BlockPos, BlockState> blocks))
            return;
        foreach (KeyValuePair<BlockPos, BlockState> block in blocks)
        {
            BlockPos pos = block.Key;
            if (TreeSpace.IsFree(primer.GetState(pos.X & ChunkMask, pos.Y, pos.Z & ChunkMask)))
                primer.SetState(pos.X & ChunkMask, pos.Y, pos.Z & ChunkMask, block.Value);
        }
    }

    internal static bool Finish(Level level, int chunkX, int chunkZ)
    {
        if (!SpilledBlocks.Get(level).Take(chunkX, chunkZ, out Dictionary<BlockPos, BlockState> blocks))
            return false;
        foreach (KeyValuePair<BlockPos, BlockState> block in blocks)
        {
            if (TreeSpace.IsFree(level.GetBlockState(block.Key)))
                level.SetBlock(block.Key, block.Value, Block.UpdateClients, false);
        }

        return true;
    }
}

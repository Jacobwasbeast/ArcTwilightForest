using System;
using System.Collections.Generic;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Chunks;

namespace ArcTwilightForest.Terrain;

internal sealed class ChunkEdits
{
    private const int Side = 2;
    private const int Width = 16;
    private const int LocalMask = Width - 1;
    private const int UnknownRainHeight = 255;
    private const int Flags = Block.UpdateClients | Block.UpdateLightIfChanged;

    [ThreadStatic] private static ChunkEdits t_open;

    private readonly Level _level;
    private readonly LevelChunk[] _chunks = new LevelChunk[Side * Side];
    private readonly bool[] _isChanged = new bool[Side * Side];
    private readonly HashSet<BlockPos> _lit = new();
    private int _chunkX;
    private int _chunkZ;

    internal ChunkEdits(Level level)
    {
        _level = level;
    }

    internal static void Set(Level level, BlockPos pos, BlockState state, int flags = Flags)
    {
        ChunkEdits open = t_open;
        if (open == null || open._level != level || !open.TrySet(pos, state))
            level.SetBlock(pos, state, flags, false);
    }

    internal void Open(int chunkX, int chunkZ)
    {
        _chunkX = chunkX;
        _chunkZ = chunkZ;
        for (int i = 0; i < _chunks.Length; ++i)
        {
            LevelChunk chunk = _level.GetChunk(chunkX + i % Side, chunkZ + i / Side);
            _chunks[i] = chunk.IsEmpty() || chunk.IsReady() ? null : chunk;
            _isChanged[i] = false;
        }

        t_open = this;
    }

    internal void Close()
    {
        t_open = null;
        for (int i = 0; i < _chunks.Length; ++i)
        {
            if (_isChanged[i])
                _chunks[i].RecalcHeightmap();
            _chunks[i] = null;
        }

        foreach (BlockPos pos in _lit)
            LevelLightCache.CheckLight(_level, LightLayerVariety.Block, pos, true, false);
        _lit.Clear();
    }

    private bool TrySet(BlockPos pos, BlockState state)
    {
        int column = (pos.X >> 4) - _chunkX;
        int row = (pos.Z >> 4) - _chunkZ;
        if ((uint)column >= Side || (uint)row >= Side || (uint)pos.Y >= Level.MaxBuildHeight)
            return false;
        int index = row * Side + column;
        LevelChunk chunk = _chunks[index];
        if (chunk == null)
            return false;
        uint x = (uint)(pos.X & LocalMask);
        uint z = (uint)(pos.Z & LocalMask);
        BlockState old = Block.StateById(chunk.Elements.Get(x, (uint)pos.Y, z, null));
        if (old == state)
            return true;
        Block oldBlock = old.GetBlock();
        Block block = state.GetBlock();
        if (!IsPlain(oldBlock) || !IsPlain(block) || chunk.Elements.GetExtraElement(x, (uint)pos.Y, z) != 0)
            return false;
        chunk.Elements.Set(x, (uint)pos.Y, z, (ushort)Block.GetStateId(state));
        MoveSkyline(chunk, pos, (int)(z << 4 | x), block);
        _isChanged[index] = true;
        if (IsLit(pos, oldBlock, block))
            _lit.Add(pos);
        if (oldBlock == block)
            return true;
        oldBlock.OnRemove(_level, pos, old);
        block.OnPlace(_level, pos, state);
        return true;
    }

    private bool IsLit(BlockPos pos, Block old, Block block)
    {
        int change = block.DefaultBlockState.GetLightBlock() - old.DefaultBlockState.GetLightBlock();
        if (change == 0)
            return false;
        if (change > 0)
            return _level.GetBrightness(LightLayerVariety.Block, pos) > 0;
        foreach (Direction side in Direction.Values)
        {
            if (_level.GetBrightness(LightLayerVariety.Block, pos.Relative(side)) > 1)
                return true;
        }

        return false;
    }

    private static bool IsPlain(Block block) => !block.BlockEntity && !block.Material.IsLiquid();

    private static void MoveSkyline(LevelChunk chunk, BlockPos pos, int column, Block block)
    {
        int above = pos.Y + 1;
        if (block.DefaultBlockState.GetLightEmission() > 0 && chunk.EmissiveMaxHeight < above)
            chunk.EmissiveMaxHeight = (ushort)above;
        if (chunk.PrecipitationHeightmap[column] <= above)
            chunk.PrecipitationHeightmap[column] = UnknownRainHeight;
        int height = chunk.Heightmap[column];
        if (block.DefaultBlockState.GetLightBlock() > 0)
        {
            if (height < above)
                chunk.Heightmap[column] = (byte)Math.Min(above, byte.MaxValue);
            return;
        }

        if (height != above)
            return;
        while (height > 0 && IsClear(chunk, pos.X & LocalMask, height - 1, pos.Z & LocalMask))
            --height;
        chunk.Heightmap[column] = (byte)height;
    }

    private static bool IsClear(LevelChunk chunk, int x, int y, int z) =>
        Block.ById(chunk.GetBlockId(x, y, z)).DefaultBlockState.GetLightBlock() == 0 &&
        Block.ById(chunk.GetExtraBlockId(x, y, z)).DefaultBlockState.GetLightBlock() == 0;
}

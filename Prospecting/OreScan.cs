using System.Collections.Generic;
using ConsolesForever.Blocks;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Chunks;

namespace ArcTwilightForest.Prospecting;

internal sealed class OreScan
{
    private const int ChunkWidth = 16;
    private const int ColumnsPerChunk = ChunkWidth * ChunkWidth;
    private const int BaseTicks = 50;
    private const int TicksPerRange = 25;

    private readonly Dictionary<Block, int> _counts = new();
    private readonly int _span;
    private int _column;

    internal OreScan(int chunkX, int chunkZ, int range)
    {
        ChunkX = chunkX;
        ChunkZ = chunkZ;
        Range = range;
        _span = range * 2 + 1;
    }

    internal int ChunkX { get; }
    internal int ChunkZ { get; }
    internal int Range { get; }
    internal IReadOnlyDictionary<Block, int> Counts => _counts;
    internal bool IsDone => _column >= ColumnCount;

    private int ColumnCount => _span * _span * ColumnsPerChunk;

    internal static int TicksFor(int range) => BaseTicks + range * TicksPerRange;

    internal int GetVolume(Level level) => ColumnCount * level.GetMaxBuildHeight();

    internal void Step(Level level)
    {
        int columns = (ColumnCount + TicksFor(Range) - 1) / TicksFor(Range);
        for (int i = 0; i < columns && !IsDone; ++i)
            Read(level, _column++);
    }

    private void Read(Level level, int column)
    {
        int chunk = column / ColumnsPerChunk;
        int chunkX = ChunkX - Range + chunk % _span;
        int chunkZ = ChunkZ - Range + chunk / _span;
        if (!level.HasChunk(chunkX, chunkZ, false))
            return;
        LevelChunk source = level.GetChunk(chunkX, chunkZ);
        int spot = column % ColumnsPerChunk;
        int x = chunkX * ChunkWidth + spot % ChunkWidth;
        int z = chunkZ * ChunkWidth + spot / ChunkWidth;
        for (int y = source.GetHighestNonEmptyY(); y >= 0; --y)
        {
            Block block = source.GetBlockState(x, y, z).GetBlock();
            _counts.TryGetValue(block, out int count);
            _counts[block] = count + 1;
        }
    }
}

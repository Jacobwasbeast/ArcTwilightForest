using System.Collections.Generic;
using ArcTwilightForest.Landmarks;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Noise;

namespace ArcTwilightForest.Terrain.Decoration;

internal sealed class ForestDecorator
{
    private const int Width = 16;
    private const int HalfChunk = 8;
    private const int Cells = 5;

    private readonly ChunkEdits _edits;
    private readonly Level _level;
    private readonly TwilightBiomeSource _biomes;
    private readonly ForestBiome[] _cells = new ForestBiome[Cells * Cells];
    private readonly WorldgenRandom _random = new();

    internal ForestDecorator(Level level, TwilightBiomeSource biomes, ChunkEdits edits)
    {
        _edits = edits;
        _level = level;
        _biomes = biomes;
    }

    internal void Decorate(int chunkX, int chunkZ, IReadOnlyList<LandmarkPlan> landmarks)
    {
        var corner = new BlockPos(chunkX * Width + HalfChunk, 0, chunkZ * Width + HalfChunk);
        _biomes.FillCells(corner.X >> 2, corner.Z >> 2, Cells, _cells);
        uint present = 0;
        foreach (ForestBiome kind in _cells)
            present |= 1u << (int)kind;
        long seed = _random.SetDecorationSeed(_level.GetSeed(), corner.X, corner.Z);
        IReadOnlyList<ForestGrowth> growths = ForestGrowths.All;
        for (int i = 0; i < growths.Count; ++i)
        {
            if (i == ForestGrowths.FirstTree)
                _edits.Open(chunkX, chunkZ);
            else if (i == ForestGrowths.TreesEnd)
                _edits.Close();
            ForestGrowth growth = growths[i];
            if ((growth.Kinds & present) == 0)
                continue;
            _random.SetSeed(seed + i);
            growth.Placement.Place(_level, _random, corner, _biomes, growth.Kinds, landmarks);
        }
    }
}

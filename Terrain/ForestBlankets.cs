using System;
using ArcTwilightForest.Trees;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels.Chunks;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Terrain;

internal sealed class ForestBlankets
{
    private const int Width = 16;
    private const int Height = 256;
    private const int CanopyHeight = 14;
    private const int IceHeight = 32;
    private const int TowerClearing = 24;
    private const int GridWidth = 5;
    private const int CellCount = GridWidth + 2;
    private const int Bare = 4;

    private readonly TwilightBiomeSource _biomes;
    private readonly ForestBiome[] _cells = new ForestBiome[CellCount * CellCount];
    private readonly int[] _density = new int[GridWidth * GridWidth];

    internal ForestBlankets(TwilightBiomeSource biomes) => _biomes = biomes;

    internal void Lay(ChunkPrimer primer, int chunkX, int chunkZ)
    {
        _biomes.FillCells(chunkX * 4 - 1, chunkZ * 4 - 1, CellCount, _cells);
        if (Array.IndexOf(_cells, ForestBiome.Glacier) >= 0)
            LayIce(primer);
        if (MeasureDensity())
            LayCanopy(primer, chunkX, chunkZ);
    }

    private void LayIce(ChunkPrimer primer)
    {
        BlockState packed = GameBlocks.PackedIce.DefaultBlockState;
        BlockState ice = GameBlocks.Ice.DefaultBlockState;
        for (int column = 0; column < Width * Width; ++column)
        {
            int x = column % Width;
            int z = column / Width;
            if (_cells[((z >> 2) + 1) * CellCount + (x >> 2) + 1] != ForestBiome.Glacier)
                continue;
            int ground = FindSurface(primer, x, z) + 1;
            for (int y = ground; y < ground + IceHeight; ++y)
                primer.SetState(x, y, z, packed);
            primer.SetState(x, ground + IceHeight, z, ice);
        }
    }

    private void LayCanopy(ChunkPrimer primer, int chunkX, int chunkZ)
    {
        BlockState leaves = TwilightTrees.HardenedDarkLeaves.DefaultBlockState;
        BlockPos center = LandmarkGrid.GetNearestCenter(chunkX, chunkZ);
        bool hasTower = _biomes.GetKind(center.X, center.Z) == ForestBiome.DarkForestCenter;
        int towerX = center.X - chunkX * Width;
        int towerZ = center.Z - chunkZ * Width;
        for (int column = 0; column < Width * Width; ++column)
        {
            int x = column % Width;
            int z = column / Width;
            float thickness = GetThickness(x, z);
            if (hasTower)
            {
                int distance = (int)MathF.Sqrt((x - towerX) * (x - towerX) + (z - towerZ) * (z - towerZ));
                thickness -= Math.Max(TowerClearing - distance, 0);
            }

            if (thickness <= 1.0f)
                continue;
            int ground = FindSurface(primer, x, z);
            if (primer.GetState(x, ground, z) == GameBlocks.Water.DefaultBlockState)
                continue;
            int bottom = ground + CanopyHeight - (int)(thickness * 0.5f);
            for (int y = bottom; y < bottom + (int)thickness; ++y)
                primer.SetState(x, y, z, leaves);
        }
    }

    private bool MeasureDensity()
    {
        bool isDark = false;
        for (int i = 0; i < _density.Length; ++i)
        {
            int dark = 0;
            for (int beside = 0; beside < 9; ++beside)
            {
                int cell = (i / GridWidth + beside / 3) * CellCount + i % GridWidth + beside % 3;
                if (_cells[cell] is ForestBiome.DarkForest or ForestBiome.DarkForestCenter)
                    ++dark;
            }

            _density[i] = dark;
            isDark |= dark > 0;
        }

        return isDark;
    }

    private float GetThickness(int x, int z)
    {
        int cell = (z >> 2) * GridWidth + (x >> 2);
        float alongX = x % 4 * 0.25f + 0.125f;
        float alongZ = z % 4 * 0.25f + 0.125f;
        float near = _density[cell] * (1.0f - alongX) + _density[cell + 1] * alongX;
        float far = _density[cell + GridWidth] * (1.0f - alongX) + _density[cell + GridWidth + 1] * alongX;
        return near * (1.0f - alongZ) + far * alongZ - Bare;
    }

    private static int FindSurface(ChunkPrimer primer, int x, int z)
    {
        BlockState air = GameBlocks.Air.DefaultBlockState;
        for (int y = Height - 1; y > 0; --y)
        {
            if (primer.GetState(x, y, z) != air)
                return y;
        }

        return 0;
    }
}

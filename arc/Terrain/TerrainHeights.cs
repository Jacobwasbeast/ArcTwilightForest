using System;
using System.Collections.Generic;
using ArcTwilightForest.Terrain.Layers;
using ConsolesForever.Levels.Generation.Noise;

namespace ArcTwilightForest.Terrain;

internal sealed class TerrainHeights
{
    internal const int Lift = 32;
    internal const int SeaLevel = Lift;
    private const int Width = 16;
    private const int CellWidth = 8;
    private const int Corners = Width / CellWidth + 1;
    private const int BlendReach = 9;
    private const int FirstCell = -3;
    private const int CellCount = 9;
    private const int CellCenter = 2;
    private const double CellSize = 4.0;
    private const double Falloff = -0.8;
    private const double DepthFactor = 9.0;
    private const double Offset = -1.25;
    private const double RidgeFactor = 6.0;
    private const double FineRidges = 4.0;
    private const int RidgeOctave = -7;
    private const int SurfaceOctave = -6;

    private static readonly double[] s_blend = MakeBlend();

    private readonly TwilightBiomeSource _biomes;
    private readonly NormalNoise _ridges;
    private readonly NormalNoise _surface;
    private readonly ForestBiome[] _cells = new ForestBiome[CellCount * CellCount];
    private readonly double[] _rowDepth = new double[Width];
    private readonly double[] _rowScale = new double[Width];
    private readonly double[] _rowDepthWeight = new double[Width];
    private readonly double[] _rowScaleWeight = new double[Width];
    private readonly double[] _depth = new double[Width * Width];
    private readonly double[] _scale = new double[Width * Width];
    private readonly double[] _depthWeight = new double[Width * Width];
    private readonly double[] _scaleWeight = new double[Width * Width];
    private readonly double[] _corners = new double[Corners * Corners];

    internal TerrainHeights(long seed, TwilightBiomeSource biomes)
    {
        _biomes = biomes;
        var random = new WorldgenRandom(seed);
        _ridges = new NormalNoise(random, RidgeOctave, new List<double> { 1.0, 2.0, 1.0, 0.0, 0.0, 0.0 });
        _surface = new NormalNoise(random, SurfaceOctave, new List<double> { 1.0, 1.0, 1.0 });
    }

    internal double GetSurfaceNoise(int x, int z) => _surface.GetValue(x, 0.0, z);

    internal void Fill(int chunkX, int chunkZ, double[] heights)
    {
        BlendBiomes(chunkX, chunkZ);
        SampleRidges(chunkX * Width, chunkZ * Width);
        for (int z = 0; z < Width; ++z)
        {
            for (int x = 0; x < Width; ++x)
            {
                int column = z * Width + x;
                heights[column] = DepthFactor * _depth[column] / _depthWeight[column] + Offset + Lift
                                  + RidgeFactor * GetRidge(x, z) * _scale[column] / _scaleWeight[column];
            }
        }
    }

    private void BlendBiomes(int chunkX, int chunkZ)
    {
        Array.Clear(_depth);
        Array.Clear(_scale);
        Array.Clear(_depthWeight);
        Array.Clear(_scaleWeight);
        _biomes.FillCells(chunkX * 4 + FirstCell, chunkZ * 4 + FirstCell, CellCount, _cells);
        for (int cellZ = 0; cellZ < CellCount; ++cellZ)
        {
            BlendRow(cellZ);
            for (int z = 0; z < Width; ++z)
            {
                double share = s_blend[z * CellCount + cellZ];
                if (share == 0.0)
                    continue;
                int row = z * Width;
                for (int x = 0; x < Width; ++x)
                {
                    _depth[row + x] += _rowDepth[x] * share;
                    _scale[row + x] += _rowScale[x] * share;
                    _depthWeight[row + x] += _rowDepthWeight[x] * share;
                    _scaleWeight[row + x] += _rowScaleWeight[x] * share;
                }
            }
        }
    }

    private void BlendRow(int cellZ)
    {
        for (int x = 0; x < Width; ++x)
        {
            double depth = 0.0;
            double scale = 0.0;
            double depthWeight = 0.0;
            double scaleWeight = 0.0;
            for (int cellX = 0; cellX < CellCount; ++cellX)
            {
                double share = s_blend[x * CellCount + cellX];
                if (share == 0.0)
                    continue;
                BiomeShape shape = BiomeShape.Of(_cells[cellZ * CellCount + cellX]);
                depth += shape.Depth * share;
                scale += shape.Scale * share;
                depthWeight += shape.DepthWeight * share;
                scaleWeight += shape.ScaleWeight * share;
            }

            _rowDepth[x] = depth;
            _rowScale[x] = scale;
            _rowDepthWeight[x] = depthWeight;
            _rowScaleWeight[x] = scaleWeight;
        }
    }

    private void SampleRidges(int blockX, int blockZ)
    {
        for (int z = 0; z < Corners; ++z)
        {
            for (int x = 0; x < Corners; ++x)
            {
                int atX = blockX + x * CellWidth;
                int atZ = blockZ + z * CellWidth;
                double fine = Math.Clamp(Center(GetSurfaceNoise(atX, atZ)), 0.0, 1.0);
                double ridge = Center(_ridges.GetValue(atX, 0.0, atZ)) * (1.0 - fine)
                               + Center(_ridges.GetValue(atX * FineRidges, 0.0, atZ * FineRidges)) * fine;
                _corners[z * Corners + x] = Math.Max(0.0, ridge);
            }
        }
    }

    private double GetRidge(int x, int z)
    {
        int corner = z / CellWidth * Corners + x / CellWidth;
        double alongX = x % CellWidth / (double)CellWidth;
        double alongZ = z % CellWidth / (double)CellWidth;
        double near = JavaMth.Lerp(alongX, _corners[corner], _corners[corner + 1]);
        double far = JavaMth.Lerp(alongX, _corners[corner + Corners], _corners[corner + Corners + 1]);
        return JavaMth.Lerp(alongZ, near, far);
    }

    private static double Center(double noise) => 0.5 + 0.5 * noise;

    private static double[] MakeBlend()
    {
        var blend = new double[Width * CellCount];
        for (int block = 0; block < Width; ++block)
        {
            int shifted = block - CellCenter;
            for (int cell = shifted - BlendReach >> 2; cell <= shifted + BlendReach >> 2; ++cell)
            {
                double distance = shifted / CellSize - cell;
                blend[block * CellCount + cell - FirstCell] = Math.Exp(distance * distance * Falloff);
            }
        }

        return blend;
    }
}

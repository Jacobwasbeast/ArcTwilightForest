using System;
using ArcTwilightForest.Clouds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Landmarks.GiantHouses;

internal sealed class GiantCloud : LandmarkPiece
{
    private const int ChunkMask = 15;
    private const int Behind = 32;
    private const int Width = 96;
    private const int Depth = 8;
    private const int Middle = Behind + 16;
    private const int Cell = GiantHouse.Block;
    private const int CoreRadius = 7;

    internal GiantCloud(int x, int y, int z) : base(Measure(x - Behind & ~ChunkMask, y, z - Behind & ~ChunkMask), null)
    {
    }

    internal override int SpawnList => -1;

    internal override void Build(PieceCanvas canvas)
    {
        BoundingBox clip = canvas.Clip;
        for (int x = clip.X0 & -Cell; x <= clip.X1; x += Cell)
        for (int z = clip.Z0 & -Cell; z <= clip.Z1; z += Cell)
            BuildCell(canvas, x, z);
    }

    private void BuildCell(PieceCanvas canvas, int x, int z)
    {
        int alongX = x - Box.X0 - Middle - Cell / 2;
        int alongZ = z - Box.Z0 - Middle - Cell / 2;
        double distance = MeasureDistance(x >> 4, z >> 4, alongX, alongZ);
        float roll = canvas.Random.NextFloat();
        double cover = distance - CoreRadius - roll * 3.0f;
        bool isMiddle = (x & ~ChunkMask) == Box.X0 + Middle && (z & ~ChunkMask) == Box.Z0 + Middle;
        int top = Box.Y1 + (!isMiddle && roll < 0.1f ? 1 : 0);
        int depth = Cell + (roll > 0.6f ? 1 : 0) + (roll > 0.9f ? 1 : 0);
        BlockState wispy = TwilightClouds.Wispy.DefaultBlockState;
        BlockState fluffy = TwilightClouds.Fluffy.DefaultBlockState;
        if (distance < CoreRadius || cover < 0.05)
        {
            FillCell(canvas, isMiddle ? fluffy : wispy, x, top, top, z);
            FillCell(canvas, fluffy, x, top - depth + 1, top - 1, z);
            FillCell(canvas, wispy, x, top - depth, top - depth, z);
        }
        else if (distance < CoreRadius + 1 || cover < 1.0)
        {
            FillCell(canvas, wispy, x, top - depth + 1, top - 1, z);
        }
    }

    private static void FillCell(PieceCanvas canvas, BlockState cloud, int x0, int y0, int y1, int z0)
    {
        for (int y = y0; y <= y1; ++y)
        for (int x = x0; x < x0 + Cell; ++x)
        for (int z = z0; z < z0 + Cell; ++z)
        {
            if (canvas.Contains(x, y, z) && canvas.Get(x, y, z).GetMaterial() == Material.Air)
                canvas.Set(cloud, x, y, z);
        }
    }

    private static double MeasureDistance(int chunkX, int chunkZ, int x, int z)
    {
        long seed = (chunkX + 8 >> 4) * 3129871L ^ (chunkZ + 8 >> 4) * 116129781L;
        seed = seed * seed * 42317861L + seed * 7L;
        int leftX = x + 5 * Pick(seed, 12) - 4 * Pick(seed, 15);
        int leftZ = z + 4 * Pick(seed, 18) - 5 * Pick(seed, 21);
        int rightX = x + 5 * Pick(seed, 9) - 4 * Pick(seed, 6);
        int rightZ = z + 4 * Pick(seed, 3) - 5 * Pick(seed, 0);
        return Math.Min(Mth.Sqrt(x * x + z * z) / 4.0f, Math.Min(
            Mth.Sqrt(leftX * leftX + leftZ * leftZ) / 3.5f, Mth.Sqrt(rightX * rightX + rightZ * rightZ) / 4.5f));
    }

    private static int Pick(long seed, int shift) => (int)(seed >> shift & 3L);

    private static BoundingBox Measure(int x, int y, int z) =>
        new(x, y - Depth, z, x + Width | ChunkMask, y, z + Width | ChunkMask);
}

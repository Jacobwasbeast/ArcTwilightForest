using System;
using ArcTwilightForest.Terrain;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks;

internal static class SoilDome
{
    internal static void Cover(PieceCanvas canvas, BlockPos foot, float radius, float steepness,
        Predicate<Block> isCovered, BlockState cover)
    {
        int reach = (int)radius;
        BoundingBox clip = canvas.Clip;
        for (int x = Math.Max(clip.X0, foot.X - reach); x <= Math.Min(clip.X1, foot.X + reach); ++x)
        for (int z = Math.Max(clip.Z0, foot.Z - reach); z <= Math.Min(clip.Z1, foot.Z + reach); ++z)
        {
            int alongX = x - foot.X;
            int alongZ = z - foot.Z;
            float height = (radius * radius - alongX * alongX - alongZ * alongZ) * steepness;
            for (int y = 0; y < height; ++y)
            {
                var pos = new BlockPos(x, foot.Y + y, z);
                if (isCovered(canvas.Level.GetBlockState(pos).GetBlock()))
                    ChunkEdits.Set(canvas.Level, pos, cover);
            }
        }
    }
}

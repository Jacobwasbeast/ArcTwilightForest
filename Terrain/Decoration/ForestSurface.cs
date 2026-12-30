using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Terrain.Decoration;

internal static class ForestSurface
{
    internal static BlockPos FindTerrain(Level level, int x, int z)
    {
        BlockPos pos = Top(level, x, z);
        while (pos.Y > 0 && !IsTerrain(level.GetBlockState(pos.Below()).GetMaterial()))
            pos = pos.Below();
        return pos;
    }

    internal static BlockPos FindFloor(Level level, int x, int z)
    {
        BlockPos pos = Top(level, x, z);
        while (pos.Y > 0 && !level.GetBlockState(pos.Below()).GetMaterial().BlocksMotion())
            pos = pos.Below();
        return pos;
    }

    internal static BlockPos FindTop(Level level, int x, int z)
    {
        BlockPos pos = Top(level, x, z);
        while (pos.Y > 0)
        {
            Material below = level.GetBlockState(pos.Below()).GetMaterial();
            if (below.BlocksMotion() || below.IsLiquid())
                return pos;
            pos = pos.Below();
        }

        return pos;
    }

    internal static bool IsClear(Level level, BlockPos corner, int width, int height, int length, bool allowsWater)
    {
        for (int i = 0; i < width * length; ++i)
        {
            BlockPos pos = corner.Offset(i % width, 0, i / width);
            if (!level.HasChunkAt(pos))
                return false;
            BlockState ground = level.GetBlockState(pos.Below());
            bool isWater = ground.GetMaterial().IsLiquid();
            if (isWater && allowsWater)
                continue;
            if (isWater || !ground.IsSolidRender() || ground.GetMaterial() == Material.Leaves)
                return false;
            for (int y = 0; y < height; ++y)
            {
                Material material = level.GetBlockState(pos.Above(y)).GetMaterial();
                if (material != Material.Air && !material.IsReplaceable() && !(allowsWater && material.IsLiquid()))
                    return false;
            }
        }

        return true;
    }

    private static BlockPos Top(Level level, int x, int z)
    {
        var pos = new BlockPos(x, level.GetHeightmapHeight(x, z), z);
        while (pos.Y < Level.MaxBuildHeight - 1 && !level.IsEmptyBlock(pos))
            pos = pos.Above();
        return pos;
    }

    private static bool IsTerrain(Material material)
    {
        return material != Material.Air && material != Material.Leaves && material != Material.Wood &&
               material != Material.Plant && material != Material.ReplaceablePlant && material != Material.TopSnow &&
               material != Material.Decoration;
    }
}

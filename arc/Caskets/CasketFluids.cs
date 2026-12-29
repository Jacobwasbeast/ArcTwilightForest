using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Caskets;

internal static class CasketFluids
{
    internal static CasketCasing FindCasing(Level level, BlockPos pos)
    {
        Material inside = level.GetLiquidBlockState(pos).GetMaterial();
        if (inside != Material.Lava && inside != Material.Water)
            return null;
        bool isOnSoulSoil = level.GetBlock(pos.Below()) == Blocks.SoulSoil;
        foreach (Direction direction in Direction.Values)
        {
            if (direction == Direction.Down)
                continue;
            BlockPos side = pos.Relative(direction);
            Material outside = level.GetLiquidBlockState(side).GetMaterial();
            if (inside == Material.Water && outside == Material.Lava)
                return CasketCasing.Stone;
            if (inside == Material.Lava && outside == Material.Water)
                return CasketCasing.Obsidian;
            if (inside == Material.Lava && isOnSoulSoil && level.GetBlock(side) == Blocks.BlueIce)
                return CasketCasing.Basalt;
        }

        return null;
    }
}

using System.Collections.Generic;
using ArcTwilightForest.Terrain;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Landmarks;

internal sealed class RegionSites : LandmarkSource
{
    private readonly Level _level;
    private readonly SiteCache _cache = new();

    internal RegionSites(Level level) => _level = level;

    internal override void AddNear(int chunkX, int chunkZ, List<LandmarkSite> sites)
    {
        int middleX = chunkX + LandmarkGrid.RegionChunks / 2 & -LandmarkGrid.RegionChunks;
        int middleZ = chunkZ + LandmarkGrid.RegionChunks / 2 & -LandmarkGrid.RegionChunks;
        for (int stepX = -1; stepX <= 1; ++stepX)
        {
            for (int stepZ = -1; stepZ <= 1; ++stepZ)
                AddReaching(Get(middleX + stepX * LandmarkGrid.RegionChunks,
                    middleZ + stepZ * LandmarkGrid.RegionChunks), chunkX, chunkZ, sites);
        }
    }

    private LandmarkSite[] Get(int chunkX, int chunkZ)
    {
        BlockPos center = LandmarkGrid.GetNearestCenter(chunkX, chunkZ);
        int centerX = center.X >> 4;
        int centerZ = center.Z >> 4;
        if (_cache.TryGet(centerX, centerZ, out LandmarkSite[] sites))
            return sites;
        LandmarkStyle[] styles = LandmarkStyles.Get(LandmarkPicker.Pick(_level, centerX, centerZ));
        sites = new LandmarkSite[styles.Length];
        for (int i = 0; i < sites.Length; ++i)
            sites[i] = new LandmarkSite(styles[i], centerX, centerZ);
        return _cache.Add(centerX, centerZ, sites);
    }
}

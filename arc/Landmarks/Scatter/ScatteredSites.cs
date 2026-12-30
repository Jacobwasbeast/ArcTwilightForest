using System;
using System.Collections.Generic;

namespace ArcTwilightForest.Landmarks.Scatter;

internal sealed class ScatteredSites : LandmarkSource
{
    private readonly long _seed;
    private readonly ScatterRule _rule;
    private readonly SiteCache _cache = new();

    internal ScatteredSites(long seed, ScatterRule rule)
    {
        _seed = seed;
        _rule = rule;
    }

    internal override void AddNear(int chunkX, int chunkZ, List<LandmarkSite> sites)
    {
        int reach = _rule.Style.Reach;
        for (int cellX = _rule.FindCell(chunkX - reach); cellX <= _rule.FindCell(chunkX + reach); ++cellX)
        {
            for (int cellZ = _rule.FindCell(chunkZ - reach); cellZ <= _rule.FindCell(chunkZ + reach); ++cellZ)
                AddReaching(Get(cellX, cellZ), chunkX, chunkZ, sites);
        }
    }

    private LandmarkSite[] Get(int cellX, int cellZ)
    {
        if (_cache.TryGet(cellX, cellZ, out LandmarkSite[] sites))
            return sites;
        return _cache.Add(cellX, cellZ, _rule.TryPlace(_seed, cellX, cellZ, out int chunkX, out int chunkZ)
            ? new[] { new LandmarkSite(_rule.Style, chunkX, chunkZ) }
            : Array.Empty<LandmarkSite>());
    }
}

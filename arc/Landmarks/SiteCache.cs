using System.Collections.Generic;
using ConsolesForever.Levels.Chunks;

namespace ArcTwilightForest.Landmarks;

internal sealed class SiteCache
{
    private const int MostSites = 256;

    private readonly Dictionary<long, LandmarkSite[]> _sites = new();
    private readonly Queue<long> _order = new();

    internal bool TryGet(int x, int z, out LandmarkSite[] sites) =>
        _sites.TryGetValue(ChunkPos.AsLong(x, z), out sites);

    internal LandmarkSite[] Add(int x, int z, LandmarkSite[] sites)
    {
        if (_sites.Count == MostSites)
            _sites.Remove(_order.Dequeue());
        long key = ChunkPos.AsLong(x, z);
        _sites.Add(key, sites);
        _order.Enqueue(key);
        return sites;
    }
}

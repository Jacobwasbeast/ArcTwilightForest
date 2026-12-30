using System;
using System.Collections.Generic;

namespace ArcTwilightForest.Landmarks;

internal abstract class LandmarkSource
{
    internal abstract void AddNear(int chunkX, int chunkZ, List<LandmarkSite> sites);

    protected static void AddReaching(LandmarkSite[] candidates, int chunkX, int chunkZ, List<LandmarkSite> sites)
    {
        foreach (LandmarkSite site in candidates)
        {
            if (Math.Abs(site.ChunkX - chunkX) <= site.Style.Reach &&
                Math.Abs(site.ChunkZ - chunkZ) <= site.Style.Reach)
                sites.Add(site);
        }
    }
}

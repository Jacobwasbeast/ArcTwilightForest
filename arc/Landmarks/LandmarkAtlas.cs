using System;
using System.Collections.Generic;
using System.Threading;
using ArcTwilightForest.Terrain;
using ConsolesForever.Core;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Biomes;
using ConsolesForever.Levels.Chunks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks;

internal sealed class LandmarkAtlas
{
    private const int MostRegions = 256;
    private const long SeedStepX = 25117L;
    private const long SeedStepZ = 151121L;

    private readonly Level _level;
    private readonly long _seed;
    private readonly GroundLevels _ground;
    private readonly Dictionary<long, LandmarkSite[]> _regions = new();
    private readonly Queue<long> _order = new();
    private readonly Lock _lock = new();

    internal LandmarkAtlas(Level level, TwilightBiomeSource biomes)
    {
        _level = level;
        _seed = level.GetSeed();
        _ground = new GroundLevels(new TerrainHeights(_seed, biomes));
    }

    internal static LandmarkAtlas Of(Level level) => (level.Dimension as TwilightDimension)?.Atlas;

    internal void Collect(int chunkX, int chunkZ, List<LandmarkPlan> plans)
    {
        plans.Clear();
        int middleX = chunkX + LandmarkGrid.RegionChunks / 2 & -LandmarkGrid.RegionChunks;
        int middleZ = chunkZ + LandmarkGrid.RegionChunks / 2 & -LandmarkGrid.RegionChunks;
        lock (_lock)
        {
            for (int stepX = -1; stepX <= 1; ++stepX)
            {
                for (int stepZ = -1; stepZ <= 1; ++stepZ)
                {
                    foreach (LandmarkSite site in GetSites(middleX + stepX * LandmarkGrid.RegionChunks,
                                 middleZ + stepZ * LandmarkGrid.RegionChunks))
                    {
                        if (Math.Abs(site.ChunkX - chunkX) <= site.Style.Reach &&
                            Math.Abs(site.ChunkZ - chunkZ) <= site.Style.Reach)
                            plans.Add(GetPlan(site));
                    }
                }
            }
        }
    }

    internal bool FindMobs(MobCategory category, BlockPos pos, out List<MobSpawnerData> mobs)
    {
        mobs = null;
        BlockPos center = LandmarkGrid.GetNearestCenter(pos.X >> 4, pos.Z >> 4);
        LandmarkSite[] sites;
        lock (_lock)
        {
            sites = GetSites(center.X >> 4, center.Z >> 4);
            foreach (LandmarkSite site in sites)
                GetPlan(site);
        }

        foreach (LandmarkSite site in sites)
        {
            if (TryFindMobs(site.Plan, center, category, pos, out mobs))
                return true;
        }

        return false;
    }

    private bool TryFindMobs(LandmarkPlan plan, BlockPos center, MobCategory category, BlockPos pos,
        out List<MobSpawnerData> mobs)
    {
        mobs = null;
        int chunkX = pos.X & ~15;
        int chunkZ = pos.Z & ~15;
        bool isPeopled = plan.Style.GetMonsters(0) != null;
        if (isPeopled && category != MobCategory.Monster &&
            plan.MobArea.Intersects(chunkX, chunkZ, chunkX | 15, chunkZ | 15))
        {
            mobs = category == MobCategory.WaterCreature ? plan.Style.GetWaterMobs() : LandmarkStyle.NoMobs;
            return true;
        }

        if (!plan.MobArea.IsInside(pos))
            return false;
        int list = isPeopled && category == MobCategory.Monster && plan.Style.HasMonsters(plan, pos) &&
                   !LandmarkConquests.IsConquered(_level, center)
            ? plan.FindSpawnList(pos)
            : -1;
        mobs = list < 0 ? LandmarkStyle.NoMobs : plan.Style.GetMonsters(list);
        return true;
    }

    private LandmarkSite[] GetSites(int chunkX, int chunkZ)
    {
        BlockPos center = LandmarkGrid.GetNearestCenter(chunkX, chunkZ);
        long key = ChunkPos.AsLong(center.X >> 4, center.Z >> 4);
        if (_regions.TryGetValue(key, out LandmarkSite[] sites))
            return sites;
        if (_regions.Count == MostRegions)
            _regions.Remove(_order.Dequeue());
        LandmarkStyle[] styles =
            LandmarkStyles.Get(LandmarkPicker.Pick(_level, center.X >> 4, center.Z >> 4));
        sites = new LandmarkSite[styles.Length];
        for (int i = 0; i < sites.Length; ++i)
            sites[i] = new LandmarkSite(styles[i], center.X >> 4, center.Z >> 4);
        _regions.Add(key, sites);
        _order.Enqueue(key);
        return sites;
    }

    private LandmarkPlan GetPlan(LandmarkSite site)
    {
        return site.Plan ??= site.Style.Plan(site.ChunkX, site.ChunkZ,
            new Random(_seed + site.ChunkX * SeedStepX + site.ChunkZ * SeedStepZ), _ground);
    }
}

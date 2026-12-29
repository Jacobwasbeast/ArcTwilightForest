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
    private readonly Dictionary<long, LandmarkRegion> _regions = new();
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
                    LandmarkRegion region = GetRegion(middleX + stepX * LandmarkGrid.RegionChunks,
                        middleZ + stepZ * LandmarkGrid.RegionChunks);
                    if (region.Style != null && Math.Abs(region.ChunkX - chunkX) <= region.Style.Reach &&
                        Math.Abs(region.ChunkZ - chunkZ) <= region.Style.Reach)
                        plans.Add(GetPlan(region));
                }
            }
        }
    }

    internal bool FindMobs(MobCategory category, BlockPos pos, out List<MobSpawnerData> mobs)
    {
        mobs = null;
        BlockPos center = LandmarkGrid.GetNearestCenter(pos.X >> 4, pos.Z >> 4);
        LandmarkPlan plan;
        lock (_lock)
        {
            LandmarkRegion region = GetRegion(center.X >> 4, center.Z >> 4);
            if (region.Style == null)
                return false;
            plan = GetPlan(region);
        }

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

    private LandmarkRegion GetRegion(int chunkX, int chunkZ)
    {
        BlockPos center = LandmarkGrid.GetNearestCenter(chunkX, chunkZ);
        long key = ChunkPos.AsLong(center.X >> 4, center.Z >> 4);
        if (_regions.TryGetValue(key, out LandmarkRegion region))
            return region;
        if (_regions.Count == MostRegions)
            _regions.Remove(_order.Dequeue());
        region = new LandmarkRegion(LandmarkStyles.Get(LandmarkPicker.Pick(_level, center.X >> 4, center.Z >> 4)),
            center.X >> 4, center.Z >> 4);
        _regions.Add(key, region);
        _order.Enqueue(key);
        return region;
    }

    private LandmarkPlan GetPlan(LandmarkRegion region)
    {
        return region.Plan ??= region.Style.Plan(region.ChunkX, region.ChunkZ,
            new Random(_seed + region.ChunkX * SeedStepX + region.ChunkZ * SeedStepZ), _ground);
    }
}

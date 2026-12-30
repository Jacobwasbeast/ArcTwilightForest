using System;
using System.Collections.Generic;
using System.Threading;
using ArcTwilightForest.Landmarks.Scatter;
using ArcTwilightForest.Terrain;
using ConsolesForever.Core;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Biomes;

namespace ArcTwilightForest.Landmarks;

internal sealed class LandmarkAtlas
{
    private readonly Level _level;
    private readonly long _seed;
    private readonly GroundLevels _ground;
    private readonly LandmarkSource[] _sources;
    private readonly List<LandmarkSite> _near = new();
    private readonly Lock _lock = new();

    internal LandmarkAtlas(Level level, TwilightBiomeSource biomes)
    {
        _level = level;
        _seed = level.GetSeed();
        _ground = new GroundLevels(_seed, biomes);
        _sources = new LandmarkSource[ScatterRules.All.Count + 1];
        _sources[0] = new RegionSites(level);
        for (int i = 1; i < _sources.Length; ++i)
            _sources[i] = new ScatteredSites(_seed, ScatterRules.All[i - 1]);
    }

    internal static LandmarkAtlas Of(Level level) => (level.Dimension as TwilightDimension)?.Atlas;

    internal void Collect(int chunkX, int chunkZ, List<LandmarkPlan> plans)
    {
        plans.Clear();
        lock (_lock)
        {
            FindNear(chunkX, chunkZ);
            foreach (LandmarkSite site in _near)
            {
                if (site.FindPlan(_seed, _ground) is { } plan)
                    plans.Add(plan);
            }
        }
    }

    internal bool FindMobs(MobCategory category, BlockPos pos, out List<MobSpawnerData> mobs)
    {
        mobs = null;
        lock (_lock)
        {
            FindNear(pos.X >> 4, pos.Z >> 4);
            foreach (LandmarkSite site in _near)
            {
                if (site.FindPlan(_seed, _ground) is { } plan && plan.Style.RulesMobs &&
                    TryFindMobs(plan, category, pos, out mobs))
                    return true;
            }
        }

        return false;
    }

    internal bool IsInside(Landmark kind, BlockPos pos) =>
        FindPlan(pos) is { } plan && Array.IndexOf(LandmarkStyles.Get(kind), plan.Style) >= 0;

    internal LandmarkPlan FindPlan(BlockPos pos)
    {
        lock (_lock)
        {
            _near.Clear();
            _sources[0].AddNear(pos.X >> 4, pos.Z >> 4, _near);
            foreach (LandmarkSite site in _near)
            {
                if (site.FindPlan(_seed, _ground) is { } plan && plan.Contains(pos))
                    return plan;
            }
        }

        return null;
    }

    internal bool HasLandmark(int chunkX, int chunkZ)
    {
        int x = chunkX << 4;
        int z = chunkZ << 4;
        lock (_lock)
        {
            _near.Clear();
            _sources[0].AddNear(chunkX, chunkZ, _near);
            foreach (LandmarkSite site in _near)
            {
                if (site.FindPlan(_seed, _ground) is { } plan && plan.MobArea.Intersects(x, z, x | 15, z | 15))
                    return true;
            }
        }

        return false;
    }

    private void FindNear(int chunkX, int chunkZ)
    {
        _near.Clear();
        foreach (LandmarkSource source in _sources)
            source.AddNear(chunkX, chunkZ, _near);
    }

    private bool TryFindMobs(LandmarkPlan plan, MobCategory category, BlockPos pos,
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
                   !LandmarkConquests.IsConquered(_level,
                       LandmarkGrid.GetNearestCenter(plan.Start.X >> 4, plan.Start.Z >> 4))
            ? plan.FindSpawnList(pos)
            : -1;
        mobs = list < 0 ? LandmarkStyle.NoMobs : plan.Style.GetMonsters(list);
        return true;
    }
}

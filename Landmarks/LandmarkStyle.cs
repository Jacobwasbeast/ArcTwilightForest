using System;
using System.Collections.Generic;
using ArcTwilightForest.Landmarks.Shaping;
using ArcTwilightForest.Terrain;
using ConsolesForever.Core;
using ConsolesForever.Levels.Biomes;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks;

internal abstract class LandmarkStyle
{
    protected const int GroundMargin = 12;

    private const int LowestRise = 1;
    private const int HighestRise = 7;
    private const int Middle = 7;

    internal static List<MobSpawnerData> NoMobs { get; } = new();

    internal abstract int Reach { get; }
    internal abstract LandmarkClearance Clearance { get; }
    internal virtual int Margin => 0;
    internal virtual int HighestMob => int.MaxValue;
    internal virtual bool IsLichTower => false;
    internal virtual bool RulesMobs => true;
    protected virtual bool IsCentered => true;
    protected virtual bool FollowsGround => false;

    internal LandmarkPlan Plan(int chunkX, int chunkZ, Random random, GroundLevels ground)
    {
        var layout = new LandmarkLayout(FindStart(chunkX, chunkZ, random, ground), random, ground);
        Lay(layout);
        return layout.Pieces.Count == 0 ? null : new LandmarkPlan(this, layout);
    }

    internal virtual void AddShapes(LandmarkPlan plan, List<TerrainShape> shapes)
    {
    }

    internal virtual bool HasMonsters(LandmarkPlan plan, BlockPos pos) => true;

    internal virtual List<MobSpawnerData> GetMonsters(int list) => null;

    internal virtual List<MobSpawnerData> GetWaterMobs() => NoMobs;

    protected abstract void Lay(LandmarkLayout layout);

    protected virtual BlockPos FindStart(int chunkX, int chunkZ, Random random, GroundLevels ground)
    {
        int offset = IsCentered ? Middle : 0;
        int x = (chunkX << 4) + offset;
        int z = (chunkZ << 4) + offset;
        return new BlockPos(x, FindHeight(ground, x, z), z);
    }

    protected virtual int FindHeight(GroundLevels ground, int x, int z)
    {
        return FollowsGround
            ? Math.Clamp(ground.GetTop(x, z), TerrainHeights.SeaLevel + LowestRise,
                TerrainHeights.SeaLevel + HighestRise)
            : TerrainHeights.SeaLevel;
    }
}

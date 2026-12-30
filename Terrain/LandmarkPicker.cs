using System;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Terrain;

internal static class LandmarkPicker
{
    private const int BlocksPerChunk = 16;
    private const int Middle = 8;
    private const int MapShift = 64;
    private const int RegionsPerMap = 8;
    private const int MapMiddle = 4;
    private const long SeedStepX = 25117L;
    private const long SeedStepZ = 151121L;

    private static readonly (Landmark Kind, int Weight)[] s_common =
    {
        (Landmark.SmallHollowHill, 6), (Landmark.MediumHollowHill, 3), (Landmark.LargeHollowHill, 1),
        (Landmark.HedgeMaze, 2), (Landmark.NagaCourtyard, 2), (Landmark.LichTower, 2)
    };

    internal static Landmark Pick(Level level, int chunkX, int chunkZ)
    {
        int x = RoundToRegion(chunkX);
        int z = RoundToRegion(chunkZ);
        var biomes = (TwilightBiomeSource)level.GetBiomeSource();
        return biomes.GetKind(x * BlocksPerChunk + Middle, z * BlocksPerChunk + Middle) switch
        {
            ForestBiome.EnchantedForest => Landmark.QuestGrove,
            ForestBiome.Lake => Landmark.QuestIsland,
            ForestBiome.Swamp => Landmark.Labyrinth,
            ForestBiome.FireSwamp => Landmark.HydraLair,
            ForestBiome.DarkForest => Landmark.KnightStronghold,
            ForestBiome.DarkForestCenter => Landmark.DarkTower,
            ForestBiome.SnowyForest => Landmark.YetiLair,
            ForestBiome.Glacier => Landmark.AuroraPalace,
            ForestBiome.Highlands => Landmark.TrollCaves,
            ForestBiome.FinalPlateau => Landmark.FinalCastle,
            _ => PickCommon(level.GetSeed(), x, z)
        };
    }

    private static int RoundToRegion(int chunk) =>
        Mth.Floor(chunk / (float)LandmarkGrid.RegionChunks + 0.5f) * LandmarkGrid.RegionChunks;

    private static Landmark PickCommon(long seed, int chunkX, int chunkZ)
    {
        int offsetX = Math.Abs((chunkX + MapShift >> 4) % RegionsPerMap);
        int offsetZ = Math.Abs((chunkZ + MapShift >> 4) % RegionsPerMap);
        if (offsetX == MapMiddle && Math.Abs(offsetZ - MapMiddle) == 1)
            return Landmark.LichTower;
        if (offsetZ == MapMiddle && Math.Abs(offsetX - MapMiddle) == 1)
            return Landmark.NagaCourtyard;
        int total = 0;
        foreach ((_, int weight) in s_common)
            total += weight;
        int roll = new Random(seed + chunkX * SeedStepX + chunkZ * SeedStepZ).NextInt(total);
        int index = 0;
        while (roll >= s_common[index].Weight)
            roll -= s_common[index++].Weight;
        return s_common[index].Kind;
    }
}

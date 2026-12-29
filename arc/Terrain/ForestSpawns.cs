using System.Collections.Generic;
using ArcTwilightForest.Mobs;
using ArcTwilightForest.Mobs.Animals;
using ArcTwilightForest.Mobs.Monsters;
using ConsolesForever.Core;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Levels.Biomes;
using ForestBiome = ArcTwilightForest.Terrain.ForestBiome;
using GameEntityType = ConsolesForever.Entities.EntityType;

namespace ArcTwilightForest.Terrain;

internal static class ForestSpawns
{
    private const int UndergroundTop = 28;

    private static readonly List<MobSpawnerData> s_deepMonsters = new();
    private static readonly List<MobSpawnerData> s_deepBats = new();

    internal static void Register()
    {
        AddUnderground();
        foreach (ForestBiome kind in new[]
                 {
                     ForestBiome.Clearing, ForestBiome.DenseForest, ForestBiome.DenseMushroomForest,
                     ForestBiome.EnchantedForest, ForestBiome.FireflyForest, ForestBiome.Forest, ForestBiome.Highlands,
                     ForestBiome.Lake, ForestBiome.MushroomForest, ForestBiome.OakSavannah, ForestBiome.Stream
                 })
            AddAnimals(TwilightBiomes.Get(kind));
        Add(TwilightBiomes.Get(ForestBiome.FinalPlateau).Creatures, TwilightAnimals.Raven, 10, 4, 4);
        Add(TwilightBiomes.Get(ForestBiome.Glacier).Creatures, TwilightAnimals.Penguin, 10, 2, 4);
        AddDarkForest(TwilightBiomes.Get(ForestBiome.DarkForest));
        AddSnowyForest(TwilightBiomes.Get(ForestBiome.SnowyForest));
        AddSpookyForest(TwilightBiomes.Get(ForestBiome.SpookyForest));
        AddSwamp(TwilightBiomes.Get(ForestBiome.Swamp));
    }

    internal static List<MobSpawnerData> GetMobs(Biome biome, MobCategory category, BlockPos pos)
    {
        if (pos.Y >= UndergroundTop || biome is not TwilightBiome forest || !HasDeepMobs(forest.Kind))
            return biome.GetMobs(category);
        if (category == MobCategory.Monster)
            return s_deepMonsters;
        return category == MobCategory.Ambient ? s_deepBats : null;
    }

    private static bool HasDeepMobs(ForestBiome kind) =>
        kind != ForestBiome.FinalPlateau && kind != ForestBiome.Thornlands;

    private static void AddUnderground()
    {
        s_deepBats.Add(new MobSpawnerData(10, GameEntityType.Bat, 1, 1));
        s_deepMonsters.Add(new MobSpawnerData(10, GameEntityType.Spider, 2, 3));
        s_deepMonsters.Add(new MobSpawnerData(10, GameEntityType.Zombie, 1, 2));
        s_deepMonsters.Add(new MobSpawnerData(10, GameEntityType.Skeleton, 1, 1));
        s_deepMonsters.Add(new MobSpawnerData(1, GameEntityType.Creeper, 1, 1));
        s_deepMonsters.Add(new MobSpawnerData(10, GameEntityType.Slime, 2, 4));
        s_deepMonsters.Add(new MobSpawnerData(1, GameEntityType.EnderMan, 1, 2));
        Add(s_deepMonsters, TwilightMonsters.Kobold, 10, 1, 3);
        for (ForestBiome kind = ForestBiome.Clearing; kind <= ForestBiome.Thornlands; ++kind)
        {
            if (!HasDeepMobs(kind))
                continue;
            Dictionary<ulong, MobSpawnCost> costs = TwilightBiomes.Get(kind).SpawnCosts;
            costs[GameEntityType.Spider] = new MobSpawnCost(0.2, 0.15);
            costs[GameEntityType.Zombie] = new MobSpawnCost(0.2, 0.15);
            costs[GameEntityType.Skeleton] = new MobSpawnCost(0.3, 0.15);
            costs[GameEntityType.Creeper] = new MobSpawnCost(0.35, 0.15);
            costs[GameEntityType.Slime] = new MobSpawnCost(0.2, 0.15);
            costs[GameEntityType.EnderMan] = new MobSpawnCost(0.4, 0.15);
            costs[TwilightMonsters.Kobold.GameType] = new MobSpawnCost(0.2, 0.15);
        }
    }

    private static void AddAnimals(Biome biome)
    {
        Add(biome.Creatures, TwilightAnimals.Bighorn, 12, 4, 4);
        Add(biome.Creatures, TwilightAnimals.Boar, 10, 4, 4);
        Add(biome.Creatures, TwilightAnimals.Deer, 15, 4, 5);
        Add(biome.Creatures, TwilightAnimals.TinyBird, 15, 4, 8);
        Add(biome.Creatures, TwilightAnimals.Squirrel, 10, 2, 4);
        Add(biome.Creatures, TwilightAnimals.DwarfRabbit, 10, 4, 5);
        Add(biome.Creatures, TwilightAnimals.Raven, 10, 1, 2);
        biome.Chickens.Add(new MobSpawnerData(10, GameEntityType.Chicken, 4, 4));
        biome.Wolves.Add(new MobSpawnerData(5, GameEntityType.Wolf, 4, 4));
    }

    private static void AddDarkForest(Biome biome)
    {
        AddMonster(biome, GameEntityType.EnderMan, 2, 1, 2, 0.75, 0.15);
        AddMonster(biome, GameEntityType.Zombie, 5, 1, 2, 0.7, 0.15);
        AddMonster(biome, GameEntityType.Skeleton, 5, 1, 2, 0.8, 0.15);
        AddMonster(biome, TwilightMonsters.MistWolf.GameType, 5, 1, 1, 0.75, 0.2);
        AddMonster(biome, TwilightMonsters.SkeletonDruid.GameType, 5, 1, 1, 0.8, 0.2);
        AddMonster(biome, TwilightMonsters.KingSpider.GameType, 1, 1, 1, 0.85, 0.25);
        AddMonster(biome, TwilightMonsters.Kobold.GameType, 10, 1, 3, 0.7, 0.15);
        AddMonster(biome, GameEntityType.Witch, 2, 1, 1, 0.75, 0.15);
    }

    private static void AddSnowyForest(Biome biome)
    {
        AddMonster(biome, TwilightMonsters.WinterWolf.GameType, 5, 1, 1, 0.6, 0.15);
        AddMonster(biome, LairMonsters.Yeti.GameType, 5, 1, 1, 0.6, 0.15);
    }

    private static void AddSpookyForest(Biome biome)
    {
        biome.AmbientCreatures.Add(new MobSpawnerData(20, GameEntityType.Bat, 2, 4));
        AddMonster(biome, GameEntityType.Spider, 50, 1, 2, 0.75, 0.25);
        AddMonster(biome, GameEntityType.Skeleton, 20, 1, 2, 0.85, 0.25);
        AddMonster(biome, TwilightMonsters.SkeletonDruid.GameType, 5, 1, 1, 0.95, 0.25);
    }

    private static void AddSwamp(Biome biome)
    {
        AddMonster(biome, GameEntityType.Zombie, 10, 1, 2, 0.7, 0.15);
        AddMonster(biome, TwilightMonsters.MosquitoSwarm.GameType, 10, 1, 1, 0.7, 0.15);
    }

    private static void AddMonster(Biome biome, ulong type, int weight, int fewest, int most, double charge,
        double budget)
    {
        biome.Monsters.Add(new MobSpawnerData(weight, type, fewest, most));
        biome.SpawnCosts[type] = new MobSpawnCost(charge, budget);
    }

    private static void Add(List<MobSpawnerData> mobs, MobKind kind, int weight, int fewest, int most) =>
        mobs.Add(new MobSpawnerData(weight, kind.GameType, fewest, most));
}

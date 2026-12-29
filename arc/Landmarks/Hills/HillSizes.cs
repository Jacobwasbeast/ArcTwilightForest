using System.Collections.Generic;
using ArcTwilightForest.Mobs.Monsters;
using ConsolesForever.Levels.Biomes;
using GameEntityType = ConsolesForever.Entities.EntityType;

namespace ArcTwilightForest.Landmarks.Hills;

internal static class HillSizes
{
    internal static HillSize MakeSmall()
    {
        ulong swarm = TwilightMonsters.SwarmSpider.GameType;
        ulong redcap = TwilightMonsters.Redcap.GameType;
        return new HillSize
        {
            Level = 1, Height = 9, Depth = 5, Reach = 3, Loot = "hill_1", Spikes = SpikeKinds.SmallHill,
            SpawnerMobs = new[]
            {
                swarm, swarm, swarm, GameEntityType.Spider, GameEntityType.Spider, GameEntityType.Spider,
                GameEntityType.Zombie, GameEntityType.Zombie, GameEntityType.Silverfish, redcap
            },
            Monsters = new List<MobSpawnerData>
            {
                new(10, GameEntityType.Spider, 4, 4), new(10, GameEntityType.Zombie, 4, 4), new(10, redcap, 4, 4),
                new(10, swarm, 4, 4), new(10, TwilightMonsters.Kobold.GameType, 4, 8)
            }
        };
    }

    internal static HillSize MakeMedium()
    {
        ulong swarm = TwilightMonsters.SwarmSpider.GameType;
        ulong redcap = TwilightMonsters.Redcap.GameType;
        return new HillSize
        {
            Level = 2, Height = 17, Depth = 7, Reach = 4, Loot = "hill_2", Spikes = SpikeKinds.MediumHill,
            SpawnerMobs = new[]
            {
                redcap, redcap, redcap, GameEntityType.Zombie, GameEntityType.Zombie, GameEntityType.Zombie,
                GameEntityType.Skeleton, GameEntityType.Skeleton, swarm, GameEntityType.CaveSpider
            },
            Monsters = new List<MobSpawnerData>
            {
                new(10, redcap, 1, 2), new(2, TwilightMonsters.RedcapSapper.GameType, 1, 2),
                new(10, TwilightMonsters.Kobold.GameType, 2, 4), new(10, GameEntityType.Skeleton, 2, 3),
                new(10, swarm, 2, 4), new(10, GameEntityType.Spider, 1, 3), new(5, GameEntityType.Creeper, 1, 2),
                new(5, LairMonsters.FireBeetle.GameType, 1, 1),
                new(5, LairMonsters.SlimeBeetle.GameType, 1, 1), new(1, GameEntityType.Witch, 1, 1)
            }
        };
    }

    internal static HillSize MakeLarge()
    {
        ulong slimeBeetle = LairMonsters.SlimeBeetle.GameType;
        ulong fireBeetle = LairMonsters.FireBeetle.GameType;
        ulong pinchBeetle = LairMonsters.PinchBeetle.GameType;
        ulong wraith = TwilightMonsters.Wraith.GameType;
        return new HillSize
        {
            Level = 3, Height = 16, Depth = 9, Reach = 5, Loot = "hill_3", Spikes = SpikeKinds.LargeHill,
            SpawnerMobs = new[]
            {
                slimeBeetle, fireBeetle, pinchBeetle, GameEntityType.Skeleton, GameEntityType.Skeleton,
                GameEntityType.Skeleton, GameEntityType.CaveSpider, GameEntityType.CaveSpider,
                GameEntityType.CaveSpider, GameEntityType.Creeper, wraith
            },
            Monsters = new List<MobSpawnerData>
            {
                new(10, TwilightMonsters.Redcap.GameType, 2, 4), new(2, TwilightMonsters.RedcapSapper.GameType, 1, 2),
                new(10, GameEntityType.Skeleton, 2, 3), new(10, GameEntityType.CaveSpider, 1, 2),
                new(10, GameEntityType.Creeper, 1, 1), new(1, GameEntityType.EnderMan, 1, 1), new(2, wraith, 1, 2),
                new(10, fireBeetle, 1, 2), new(10, slimeBeetle, 1, 2), new(10, pinchBeetle, 1, 2),
                new(1, GameEntityType.Witch, 1, 1)
            }
        };
    }
}

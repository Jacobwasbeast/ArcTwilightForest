using System;
using System.Collections.Generic;
using ArcTwilightForest.Landmarks.Templates;
using ArcTwilightForest.Mobs.Monsters;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Landmarks.LichTowers;

internal static class TowerMasonry
{
    private const int DecayStart = 3;
    private const float DecayStep = 0.025f;
    private const int DecayLevels = 8;
    private const short BridgeSpawnRange = 4;
    private const short RoomSpawnRange = 2;

    private static readonly StairDecay[] s_decay = MakeDecay();
    private static readonly WoodSwap s_swap = WoodSwap.MakeBoth("twilight_oak", "canopy");

    private static readonly SpawnerMix s_bridgeMobs = new(BridgeSpawnRange, EntityType.Skeleton, EntityType.Skeleton,
        EntityType.Zombie, TwilightMonsters.SwarmSpider.GameType);

    private static readonly SpawnerMix s_roomMobs = new(RoomSpawnRange, EntityType.Spider, EntityType.CaveSpider,
        TwilightMonsters.SwarmSpider.GameType, TwilightMonsters.HedgeSpider.GameType, EntityType.Skeleton,
        EntityType.Zombie, EntityType.Zombie, EntityType.Zombie, EntityType.Zombie);

    internal static BlockChange[] Aged { get; } = Wrap();
    internal static BlockChange[] Soft { get; } = Wrap(SoftReplacement.Rule);
    internal static BlockChange[] Base { get; } = Wrap(StairsOverMasonry.Rule);
    internal static BlockChange[] Room { get; } = Wrap(s_roomMobs);
    internal static BlockChange[] MobBridge { get; } = Wrap(s_bridgeMobs);

    internal static BlockChange[] SwappedMobBridge { get; } =
    {
        s_bridgeMobs, AgedMasonry.StoneBricks, AgedMasonry.Cobblestone, InfestedMasonry.Rule, s_swap
    };

    internal static BlockChange[] GetSegment(int depth)
    {
        int level = Math.Clamp((depth - DecayStart + 1) / 2, 0, DecayLevels - 1);
        return new BlockChange[]
        {
            AgedMasonry.StoneBricks, AgedMasonry.Cobblestone, InfestedMasonry.Rule, s_decay[level]
        };
    }

    private static BlockChange[] Wrap(BlockChange first = null)
    {
        var changes = new List<BlockChange>();
        if (first != null)
            changes.Add(first);
        changes.Add(AgedMasonry.StoneBricks);
        changes.Add(AgedMasonry.Cobblestone);
        changes.Add(InfestedMasonry.Rule);
        return changes.ToArray();
    }

    private static StairDecay[] MakeDecay()
    {
        var levels = new StairDecay[DecayLevels];
        for (int i = 0; i < levels.Length; ++i)
            levels[i] = new StairDecay(DecayStep * (i + 1));
        return levels;
    }
}

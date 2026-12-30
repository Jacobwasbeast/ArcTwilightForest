using System.Collections.Generic;
using ArcTwilightForest.Candles;
using ArcTwilightForest.Castle;
using ArcTwilightForest.Frost;
using ArcTwilightForest.MagicWood;
using ArcTwilightForest.Mobs.Bosses;
using ArcTwilightForest.Trophies;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcTwilightForest.Spawners;

internal static class SpawnerSparks
{
    private const string NameTag = "type";

    private static readonly Dictionary<string, ParticleType> s_byName = new();
    private static readonly Dictionary<Item, ParticleType[]> s_byItem = new();

    internal static void Register()
    {
        Name("minecraft:smoke", ParticleType.ParticleSmoke);
        Name("minecraft:crit", ParticleType.ParticleCrit);
        Name("minecraft:crimson_spore", ParticleType.ParticleCrimsonSpore);
        Name("minecraft:flame", ParticleType.ParticleFlame);
        Name("minecraft:dust", ParticleType.ParticleRedDust);
        Name("minecraft:falling_water", ParticleType.ParticleDripWater);
        Name(TwilightRegistry.Id("ominous_flame").ToString(), CandleFlames.Ominous);
        Name(TwilightRegistry.Id("snow").ToString(), TwilightFrost.Snow);
        Name(TwilightRegistry.Id("snow_warning").ToString(), TwilightFrost.Warning);
        Name(TwilightRegistry.Id("annihilate").ToString(), TwilightCastle.Annihilate);
        Name(TwilightRegistry.Id("transformation_particle").ToString(), CoreSparks.Transformed);
        Give(TwilightTrophies.Naga, TwilightBosses.Naga, ParticleType.ParticleSmoke, ParticleType.ParticleCrit);
        Give(TwilightTrophies.Lich, TwilightBosses.Lich, ParticleType.ParticleSmoke, CandleFlames.Ominous);
        Give(TwilightTrophies.Minoshroom, TwilightBosses.Minoshroom, ParticleType.ParticleSmoke,
            ParticleType.ParticleCrimsonSpore);
        Give(TwilightTrophies.Hydra, TwilightBosses.Hydra, ParticleType.ParticleSmoke, ParticleType.ParticleFlame);
        Give(TwilightTrophies.KnightPhantom, TwilightBosses.KnightPhantom, ParticleType.ParticleSmoke,
            CandleFlames.Ominous);
        Give(TwilightTrophies.UrGhast, TwilightBosses.UrGhast, ParticleType.ParticleSmoke,
            ParticleType.ParticleRedDust);
        Give(TwilightTrophies.AlphaYeti, TwilightBosses.AlphaYeti, TwilightFrost.Snow, ParticleType.ParticleDripWater);
        Give(TwilightTrophies.SnowQueen, TwilightBosses.SnowQueen, TwilightFrost.Snow, TwilightFrost.Warning);
        s_byItem.Add(Item.ByBlock(TwilightBosses.PlateauBoss.Spawner), new[] { TwilightCastle.Annihilate });
        s_byItem.Add(TwilightTrophies.QuestRam.Item, new[] { CoreSparks.Transformed });
    }

    internal static bool TryGet(Item item, out ParticleType[] sparks) => s_byItem.TryGetValue(item, out sparks);

    internal static void Save(CompoundTag tag, string key, List<ParticleType> sparks)
    {
        var list = new ListTag();
        foreach ((string name, ParticleType spark) in s_byName)
        {
            if (!sparks.Contains(spark))
                continue;
            var entry = new CompoundTag();
            entry.PutString(NameTag, name);
            list.Add(entry);
        }

        tag.Put(key, list);
    }

    internal static void Load(CompoundTag tag, string key, List<ParticleType> sparks)
    {
        sparks.Clear();
        ListTag list = tag.GetList(key, Tag.TagCompound);
        for (int i = 0; i < list.Size(); ++i)
            if (s_byName.TryGetValue(list.GetCompound(i).GetString(NameTag), out ParticleType spark))
                sparks.Add(spark);
    }

    private static void Name(string name, ParticleType spark) => s_byName.Add(name, spark);

    private static void Give(TrophyKind trophy, BossKind boss, params ParticleType[] sparks)
    {
        s_byItem.Add(trophy.Item, sparks);
        s_byItem.Add(Item.ByBlock(boss.Spawner), sparks);
    }
}

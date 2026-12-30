using System.Collections.Generic;
using Arc.Api.BlockEntities;
using Arc.Api.Entity;
using Arc.Api.ObjectBuilder;
using ArcTwilightForest.Building;
using ArcTwilightForest.Frost;
using ArcTwilightForest.Mobs.Bosses.AuroraPalace;
using ArcTwilightForest.Mobs.Bosses.DarkTower;
using ArcTwilightForest.Mobs.Bosses.HydraLair;
using ArcTwilightForest.Mobs.Bosses.Labyrinth;
using ArcTwilightForest.Mobs.Bosses.Necromancy;
using ArcTwilightForest.Mobs.Bosses.Snake;
using ArcTwilightForest.Mobs.Bosses.Stronghold;
using ArcTwilightForest.Mobs.Bosses.YetiLair;
using ArcTwilightForest.Terrain;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Mobs.Bosses;

internal static class TwilightBosses
{
    private const float SpawnerResistance = 3600000.0f * 0.8f;

    private static readonly List<Block> s_spawners = new();

    internal static BossKind Naga { get; private set; }
    internal static BossKind Lich { get; private set; }
    internal static BossKind Minoshroom { get; private set; }
    internal static BossKind AlphaYeti { get; private set; }
    internal static BossKind Hydra { get; private set; }
    internal static BossKind KnightPhantom { get; private set; }
    internal static BossKind UrGhast { get; private set; }
    internal static BossKind SnowQueen { get; private set; }
    internal static BossKind PlateauBoss { get; private set; }
    internal static BlockEntityType<BossSpawnerEntity> SpawnerType { get; private set; }

    internal static void Register()
    {
        BossSounds.Register();
        SoundEvent nagaHurt = MobVoice.Sound("naga", "hurt");
        Naga = Add("naga", Build<Naga>((type, level) => new Naga(level), 2.0f, 3.0f).FireImmune(),
            new MobVoice { Ambient = MobVoice.Sound("naga", "hiss"), Hurt = nagaHurt, Death = nagaHurt }, 0xA4D316,
            0x1B380B, Landmark.NagaCourtyard, 0x5E9916,
            new BossSummons(level => new Naga(level), ParticleType.ParticleCrit) { IsFarSighted = true });
        Naga.Mob.MakeFallProof();
        Snake.Naga.DefineData(Naga.Mob.GameType);
        Lich = Add("lich", Build<Lich>((type, level) => new Lich(level), 0.8f, 2.5f),
            new MobVoice
            {
                Ambient = BossSounds.LichAmbient, Hurt = MobVoice.Sound("lich", "hurt"),
                Death = MobVoice.Sound("lich", "death")
            }, 0xACA489, 0x360472, Landmark.LichTower, 0xFF0000, new LichSummons());
        TwilightLich.Register();
        AddLairBosses();
        AddHydra();
        AddKnights();
        AddUrGhast();
        AddSnowQueen();
        AddPlateauBoss();
        SpawnerType = TwilightRegistry.AddType("boss_spawner", () => new BossSpawnerEntity(), s_spawners.ToArray());
    }

    private static void AddLairBosses()
    {
        Minoshroom = Add("minoshroom", Build<Minoshroom>((type, level) => new Minoshroom(level), 1.49f, 2.5f),
            new MobVoice
            {
                Ambient = BossSounds.MinoshroomAmbient, Hurt = MobVoice.Sound("minoshroom", "hurt"),
                Death = MobVoice.Sound("minoshroom", "death"), Step = MobVoice.Sound("minoshroom", "step"),
                PitchShift = -0.3f
            }, 0xA81012, 0xAA7D66, Landmark.Labyrinth, 0xFF0000,
            new BossSummons(level => new Minoshroom(level), ParticleType.ParticleCrimsonSpore) { Highest = 4 });
        Labyrinth.Minoshroom.Register(Minoshroom.Mob.GameType);
        AlphaYeti = Add("alpha_yeti", Build<AlphaYeti>((type, level) => new AlphaYeti(level), 3.8f, 5.0f),
            new MobVoice
            {
                Ambient = BossSounds.YetiGrowl, Hurt = MobVoice.Sound("alpha_yeti", "hurt"),
                Death = MobVoice.Sound("alpha_yeti", "death")
            }, 0xCDCDCD, 0x29486E, Landmark.YetiLair, 0xB4F0F0,
            new BossSummons(level => new AlphaYeti(level), ParticleType.ParticleDripWater) { Lowest = -4 });
        TwilightYeti.Register();
    }

    private static void AddHydra()
    {
        Hydra = Add("hydra", Build<Hydra>((type, level) => new Hydra(level), 16.0f, 12.0f).FireImmune(),
            new MobVoice
            {
                Ambient = BossSounds.HydraGrowl, Hurt = MobVoice.Sound("hydra", "hurt"),
                Death = MobVoice.Sound("hydra", "death")
            }, 0x142940, 0x29806B, Landmark.HydraLair, 0x05EBB9,
            new BossSummons(level => new Hydra(level), ParticleType.ParticleFlame) { IsFarSighted = true });
        TwilightHydra.Register();
    }

    private static void AddKnights()
    {
        KnightPhantom = Add("knight_phantom",
            Build<KnightPhantom>((type, level) => new KnightPhantom(level), Stronghold.KnightPhantom.Width,
                Stronghold.KnightPhantom.Height),
            new MobVoice
            {
                Ambient = BossSounds.PhantomAmbient, Hurt = MobVoice.Sound("knight_phantom", "hurt"),
                Death = MobVoice.Sound("knight_phantom", "death")
            }, 0xA6673B, 0xD3E7BC, Landmark.KnightStronghold, 0x86BF37, new KnightSummons(),
            "knight_phantom.plural");
        KnightPhantom.Mob.MakeFallProof();
        TwilightKnights.Register();
    }

    private static void AddUrGhast()
    {
        UrGhast = Add("ur_ghast",
            Build<UrGhast>((type, level) => new UrGhast(level), DarkTower.UrGhast.Width, DarkTower.UrGhast.Height)
                .FireImmune(),
            new MobVoice
            {
                Ambient = BossSounds.GhastAmbient, Hurt = MobVoice.Sound("ur_ghast", "hurt"),
                Death = MobVoice.Sound("ur_ghast", "death")
            }, 0xBCBCBC, 0xB77878, Landmark.DarkTower, 0xFF0000,
            new BossSummons(level => new UrGhast(level), ParticleType.ParticleRedDust) { Lowest = -4 });
        UrGhast.Mob.MakeFallProof();
        TwilightGhast.Register();
    }

    private static void AddSnowQueen()
    {
        SnowQueen = Add("snow_queen", Build<SnowQueen>((type, level) => new SnowQueen(level), 0.7f, 2.5f),
            new MobVoice
            {
                Ambient = BossSounds.QueenAmbient, Hurt = MobVoice.Sound("snow_queen", "hurt"),
                Death = MobVoice.Sound("snow_queen", "death")
            }, 0xB1B2D4, 0x87006E, Landmark.AuroraPalace, 0x8CF0F0,
            new BossSummons(level => new SnowQueen(level), TwilightFrost.Snow) { Lowest = -4 });
        SnowQueen.Mob.MakeFallProof();
        TwilightQueen.Register();
    }

    private static void AddPlateauBoss()
    {
        const string name = "plateau_boss";
        MobKind mob = MobRegistry.Add(name,
            Build<PlateauBoss>((type, level) => new PlateauBoss(level), 1.0f, 1.0f).FireImmune(), new MobVoice());
        PlateauBoss = new BossKind(mob, name, Landmark.FinalCastle, 0xFFFFFF);
        AddSpawner(PlateauBoss, "final_boss", new UnfinishedSummons());
        Bosses.PlateauBoss.DefineData(mob.GameType);
    }

    private static ArcEntityTypeBuilder<T> Build<T>(EntityType<T>.EntityFactory create, float width, float height)
        where T : Mob => MobRegistry.Build(SpawnGroup.Monster, create, width, height);

    private static BossKind Add<T>(string name, ArcEntityTypeBuilder<T> builder, MobVoice voice, int shell, int spots,
        Landmark lair, uint tint, BossSummons summons, string title = null) where T : Mob
    {
        var boss = new BossKind(MobRegistry.Add(name, builder, voice, shell, spots), title ?? name, lair, tint);
        AddSpawner(boss, name, summons);
        return boss;
    }

    private static void AddSpawner(BossKind boss, string name, BossSummons summons)
    {
        boss.Spawner = BuildingBlocks.Add(name + "_boss_spawner", new BossSpawnerBlock(summons),
            ArcBlockSettings.Of(Material.Stone).Strength(-1.0f, SpawnerResistance).Sounds(SoundType.Metal).NonOpaque());
        s_spawners.Add(boss.Spawner);
    }
}

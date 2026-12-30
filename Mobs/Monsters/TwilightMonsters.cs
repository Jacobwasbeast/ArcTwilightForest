using Arc.Api.Entity;
using Arc.Api.ObjectBuilder;
using ConsolesForever.Core;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Sounds;
using GameEntityType = ConsolesForever.Entities.EntityType;

namespace ArcTwilightForest.Mobs.Monsters;

internal static class TwilightMonsters
{
    private const float LowPitch = -0.4f;

    internal static MobKind HedgeSpider { get; private set; }
    internal static MobKind HostileWolf { get; private set; }
    internal static MobKind KingSpider { get; private set; }
    internal static MobKind Kobold { get; private set; }
    internal static MobKind MazeSlime { get; private set; }
    internal static MobKind Minotaur { get; private set; }
    internal static MobKind MistWolf { get; private set; }
    internal static MobKind MosquitoSwarm { get; private set; }
    internal static MobKind Redcap { get; private set; }
    internal static MobKind RedcapSapper { get; private set; }
    internal static MobKind SkeletonDruid { get; private set; }
    internal static MobKind SwarmSpider { get; private set; }
    internal static MobKind WinterWolf { get; private set; }
    internal static MobKind Wraith { get; private set; }
    internal static MobVoice TinyMazeSlimeVoice { get; private set; }
    internal static ResourceLocation LargeMazeSlimeLoot { get; } =
        new(TwilightForestMod.Id, "entities/maze_slime_large");
    internal static ParticleType MazestoneDust { get; private set; }
    internal static SoundEvent DruidShoot { get; private set; }
    internal static SoundEvent HostileWolfTarget { get; private set; }
    internal static SoundEvent KoboldMunch { get; private set; }
    internal static SoundEvent MinotaurAttack { get; private set; }
    internal static SoundEvent MistWolfTarget { get; private set; }
    internal static SoundEvent WinterWolfShoot { get; private set; }
    internal static SoundEvent WinterWolfTarget { get; private set; }

    internal static void Register()
    {
        DruidShoot = MobVoice.Sound("skeleton_druid", "shoot");
        HostileWolfTarget = MobVoice.Sound("hostile_wolf", "target");
        KoboldMunch = MobVoice.Sound("kobold", "munch");
        MinotaurAttack = MobVoice.Sound("minotaur", "attack");
        MistWolfTarget = MobVoice.Sound("mist_wolf", "target");
        WinterWolfShoot = MobVoice.Sound("winter_wolf", "shoot");
        WinterWolfTarget = MobVoice.Sound("winter_wolf", "target");
        MazestoneDust = TwilightRegistry.AddParticle("mazestone_dust");
        TinyMazeSlimeVoice = MakeSlimeVoice("maze_slime_small");
        AddSpiders();
        AddWolves();
        AddHumanoids();
        MosquitoSwarm = Add("mosquito_swarm",
            Build<MosquitoSwarm>((type, level) => new MosquitoSwarm(level), 0.7f, 1.9f),
            new MobVoice { Ambient = MobVoice.Sound("mosquito", "ambient") }, 0x080904, 0x2D2F21).MakeFallProof();
        MazeSlime = Add("maze_slime",
            Build<MazeSlime>((type, level) => new MazeSlime(level), 0.52f, 0.52f).ParentType(GameEntityType.Slime),
            MakeSlimeVoice("maze_slime"), 0xA3A3A3, 0x2A3B17);
    }

    private static void AddSpiders()
    {
        HedgeSpider = AddSpider<HedgeSpider>("hedge_spider", (type, level) => new HedgeSpider(level), 1.4f, 0.9f,
            0x235F13, 0x562653);
        KingSpider = AddSpider<KingSpider>("king_spider", (type, level) => new KingSpider(level), 1.6f, 1.6f, 0x2C1A0E,
            0xFFC017);
        SwarmSpider = AddSpider<SwarmSpider>("swarm_spider", (type, level) => new SwarmSpider(level), 0.8f, 0.4f,
            0x32022E, 0x17251E, 0.5f);
    }

    private static void AddWolves()
    {
        HostileWolf = Add("hostile_wolf", Build<HostileWolf>((type, level) => new HostileWolf(level), 0.6f, 0.85f),
            MakeWolfVoice("hostile_wolf", 0.0f), 0xD7D3D3, 0xAB1E14);
        MistWolf = Add("mist_wolf", Build<MistWolf>((type, level) => new MistWolf(level), 1.4f, 1.9f),
            MakeWolfVoice("mist_wolf", LowPitch), 0x3A1411, 0xE2C88A);
        WinterWolf = Add("winter_wolf", Build<WinterWolf>((type, level) => new WinterWolf(level), 1.4f, 1.9f),
            MakeWolfVoice("winter_wolf", LowPitch), 0xDFE3E5, 0xB2BCCA);
        Monsters.WinterWolf.DefineData(WinterWolf.GameType);
    }

    private static void AddHumanoids()
    {
        Kobold = Add("kobold", Build<Kobold>((type, level) => new Kobold(level), 0.8f, 1.1f), MobVoice.Of("kobold"),
            0x372096, 0x895D1B);
        Minotaur = Add("minotaur", Build<Minotaur>((type, level) => new Minotaur(level), 0.6f, 2.1f),
            MobVoice.Of("minotaur", true, -0.3f), 0x3F3024, 0xAA7D66);
        MobVoice redcap = MobVoice.Of("redcap");
        Redcap = Add("redcap", Build<Redcap>((type, level) => new Redcap(level), 0.9f, 1.4f), redcap, 0x3B3A6C,
            0xAB1E14);
        RedcapSapper = Add("redcap_sapper", Build<RedcapSapper>((type, level) => new RedcapSapper(level), 0.9f, 1.4f),
            redcap, 0x575D21, 0xAB1E14);
        SkeletonDruid = Add("skeleton_druid",
            Build<SkeletonDruid>((type, level) => new SkeletonDruid(level), 0.6f, 1.99f)
                .ParentType(GameEntityType.AbstractSkeleton), MobVoice.Of("skeleton_druid", true), 0xA3A3A3, 0x2A3B17);
        Wraith = Add("wraith", Build<Wraith>((type, level) => new Wraith(level), 0.6f, 2.1f)
            .ParentType(GameEntityType.FlyingMob | GameEntityType.Enemy).FireImmune(), MobVoice.Of("wraith"), 0x505050,
            0x838383);
        Monsters.Kobold.DefineData(Kobold.GameType);
        Monsters.Minotaur.DefineData(Minotaur.GameType);
        Monsters.SkeletonDruid.DefineData(SkeletonDruid.GameType);
    }

    private static MobVoice MakeWolfVoice(string wolf, float pitchShift) => new()
    {
        Ambient = MobVoice.Sound(wolf, "ambient"), Hurt = MobVoice.Sound(wolf, "hurt"),
        Death = MobVoice.Sound(wolf, "death"), Step = SoundEvents.WolfStep, PitchShift = pitchShift
    };

    private static MobVoice MakeSlimeVoice(string slime) => new()
    {
        Hurt = MobVoice.Sound(slime, "hurt"), Death = MobVoice.Sound(slime, "death"),
        Step = MobVoice.Sound(slime, "squish")
    };

    private static ArcEntityTypeBuilder<T> Build<T>(EntityType<T>.EntityFactory create, float width, float height)
        where T : Mob => MobRegistry.Build(SpawnGroup.Monster, create, width, height);

    private static MobKind Add<T>(string name, ArcEntityTypeBuilder<T> builder, MobVoice voice, int shell, int spots)
        where T : Mob => MobRegistry.Add(name, builder, voice, shell, spots);

    private static MobKind AddSpider<T>(string name, EntityType<T>.EntityFactory create, float width, float height,
        int shell, int spots, float pitchShift = 0.0f) where T : ForestSpider
    {
        return Add(name, Build(create, width, height).ParentType(GameEntityType.Spider),
            MobVoice.Of(name, true, pitchShift), shell, spots);
    }
}

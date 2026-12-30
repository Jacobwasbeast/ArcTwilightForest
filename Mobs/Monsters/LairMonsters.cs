using Arc.Api.Entity;
using Arc.Api.ObjectBuilder;
using ArcTwilightForest.Mobs.Monsters.Goblins;
using ArcTwilightForest.Mobs.Mounts;
using ConsolesForever.Blocks;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Mobs.Monsters;

internal static class LairMonsters
{
    internal static MobKind BlockChainGoblin { get; private set; }
    internal static MobKind FireBeetle { get; private set; }
    internal static MobKind HelmetCrab { get; private set; }
    internal static MobKind LowerGoblinKnight { get; private set; }
    internal static MobKind PinchBeetle { get; private set; }
    internal static MobKind SlimeBeetle { get; private set; }
    internal static MobKind Troll { get; private set; }
    internal static MobKind UpperGoblinKnight { get; private set; }
    internal static MobKind Yeti { get; private set; }
    internal static MobVoice MuffledKnightVoice { get; private set; }
    internal static SoundEvent FireBeetleShoot { get; private set; }
    internal static SoundEvent SlimeBeetleSquish { get; private set; }
    internal static SoundEvent TrollGrab { get; private set; }
    internal static SoundEvent TrollThrow { get; private set; }
    internal static GripSounds YetiGrip { get; private set; }
    internal static Block Berry { get; private set; }
    internal static Block UnripeBerry { get; private set; }

    internal static void Register()
    {
        HostileGrip.Register();
        Flinging.Register();
        FireBeetleShoot = MobVoice.Sound("fire_beetle", "shoot");
        SlimeBeetleSquish = MobVoice.Sound("slime_beetle", "squish");
        TrollGrab = MobVoice.Sound("troll", "grab_rock");
        TrollThrow = MobVoice.Sound("troll", "throw_rock");
        YetiGrip = new GripSounds
        {
            Grab = MobVoice.Sound("yeti", "grab"), Throw = MobVoice.Sound("yeti", "throw"), LowPitch = 1.25f,
            PitchSpread = 0.5f
        };
        Berry = TwilightRegistry.FindBlock("trollber");
        UnripeBerry = TwilightRegistry.FindBlock("unripe_trollber");
        AddCrawlers();
        AddGoblins();
        Troll = Add("troll", Build<Troll>((type, level) => new Troll(level), 1.4f, 2.4f), MobVoice.Of("troll"),
            0x9EA98F, 0xB0948E);
        Yeti = Add("yeti", Build<Yeti>((type, level) => new Yeti(level), 1.4f, 2.4f),
            new MobVoice
            {
                Ambient = MobVoice.Sound("yeti", "growl"), Hurt = MobVoice.Sound("yeti", "hurt"),
                Death = MobVoice.Sound("yeti", "death"), PitchShift = 0.55f
            }, 0xDEDEDE, 0x4675BB);
        Monsters.Troll.DefineData(Troll.GameType);
        Monsters.Yeti.DefineData(Yeti.GameType);
    }

    private static void AddCrawlers()
    {
        FireBeetle = Add("fire_beetle",
            Build<FireBeetle>((type, level) => new FireBeetle(level), 1.1f, 0.5f).FireImmune(),
            MobVoice.Of("fire_beetle", true), 0x1D0B00, 0xCB6F25);
        SlimeBeetle = Add("slime_beetle", Build<SlimeBeetle>((type, level) => new SlimeBeetle(level), 0.9f, 0.5f),
            MobVoice.Of("slime_beetle", true), 0x0C1606, 0x60A74C);
        PinchBeetle = Add("pinch_beetle", Build<PinchBeetle>((type, level) => new PinchBeetle(level), 1.2f, 0.5f),
            MobVoice.Of("pinch_beetle", true), 0xBC9327, 0x241609);
        HelmetCrab = Add("helmet_crab", Build<HelmetCrab>((type, level) => new HelmetCrab(level), 0.8f, 1.1f),
            MobVoice.Of("helmet_crab", true), 0xFB904B, 0xD3E7BC);
        Monsters.FireBeetle.DefineData(FireBeetle.GameType);
        Monsters.HelmetCrab.DefineData(HelmetCrab.GameType);
    }

    private static void AddGoblins()
    {
        MobVoice knight = MobVoice.Of("goblin_knight");
        MuffledKnightVoice = MobVoice.Of("goblin_knight.muffled");
        BlockChainGoblin = Add("blockchain_goblin",
            Build<BlockChainGoblin>((type, level) => new BlockChainGoblin(level), 0.9f, 1.4f),
            MobVoice.Of("blockchain_goblin"), 0xD3E7BC, 0x1F3FFF);
        LowerGoblinKnight = Add("lower_goblin_knight",
            Build<LowerGoblinKnight>((type, level) => new LowerGoblinKnight(level), 0.7f, 1.1f), knight, 0x566055,
            0xD3E7BC);
        UpperGoblinKnight = MobRegistry.Add("upper_goblin_knight",
            Build<UpperGoblinKnight>((type, level) => new UpperGoblinKnight(level), 1.1f, 1.3f), knight);
        Goblins.BlockChainGoblin.DefineData(BlockChainGoblin.GameType);
        Goblins.LowerGoblinKnight.DefineData(LowerGoblinKnight.GameType);
        Goblins.UpperGoblinKnight.DefineData(UpperGoblinKnight.GameType);
    }

    private static ArcEntityTypeBuilder<T> Build<T>(EntityType<T>.EntityFactory create, float width, float height)
        where T : Mob => MobRegistry.Build(SpawnGroup.Monster, create, width, height);

    private static MobKind Add<T>(string name, ArcEntityTypeBuilder<T> builder, MobVoice voice, int shell, int spots)
        where T : Mob => MobRegistry.Add(name, builder, voice, shell, spots);
}

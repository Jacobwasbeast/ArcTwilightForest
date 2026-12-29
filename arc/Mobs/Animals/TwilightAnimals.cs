using Arc.Api.Entity;
using Arc.Api.Resource;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Mobs.Animals;

internal static class TwilightAnimals
{
    internal const SpawnPlacementType Anywhere = SpawnPlacementType.SpawnPlacementType1;

    internal static MobKind Bighorn { get; private set; }
    internal static MobKind Boar { get; private set; }
    internal static MobKind Deer { get; private set; }
    internal static MobKind DwarfRabbit { get; private set; }
    internal static MobKind Penguin { get; private set; }
    internal static MobKind QuestRam { get; private set; }
    internal static MobKind Raven { get; private set; }
    internal static MobKind Squirrel { get; private set; }
    internal static MobKind TinyBird { get; private set; }
    internal static SoundEvent BirdSong { get; private set; }
    internal static SoundEvent BirdTakeoff { get; private set; }
    internal static SoundEvent DeerEat { get; private set; }

    internal static void Register()
    {
        BirdSong = MobVoice.Sound("tiny_bird", "song");
        BirdTakeoff = MobVoice.Sound("tiny_bird", "takeoff");
        DeerEat = MobVoice.Sound("deer", "eat");
        Bighorn = Add<Bighorn>("bighorn_sheep", (type, level) => new Bighorn(level), 0.9f, 1.3f,
            MobVoice.Of("bighorn_sheep", true), 0xDBCEAF, 0xD7C771);
        Boar = Add<Boar>("boar", (type, level) => new Boar(level), 0.9f, 0.9f, MobVoice.Of("boar", true), 0x83653B,
            0xFFEFCA);
        Deer = Add<Deer>("deer", (type, level) => new Deer(level), 0.7f, 1.8f, MobVoice.Of("deer"), 0x7B4D2E,
            0x4B241D);
        DwarfRabbit = Add<DwarfRabbit>("dwarf_rabbit", (type, level) => new DwarfRabbit(level), 0.4f, 0.4f,
            MobVoice.Of("dwarf_rabbit"), 0xFEFEEE, 0xCCAA99);
        Penguin = Add<Penguin>("penguin", (type, level) => new Penguin(level), 0.5f, 0.9f, MobVoice.Of("penguin"),
            0x12151B, 0xF9EDD2).MakeFallProof();
        QuestRam = Add<QuestRam>("quest_ram", (type, level) => new QuestRam(level), 1.25f, 2.9f,
            MobVoice.Of("quest_ram", true), 0xFEFEEE, 0x33AADD);
        Raven = Add<Raven>("raven", (type, level) => new Raven(level), 0.3f, 0.5f, MakeBirdVoice("raven", "caw",
            "squawk"), 0x000011, 0x222233).MakeFallProof();
        Squirrel = Add<Squirrel>("squirrel", (type, level) => new Squirrel(level), 0.3f, 0.5f,
            MobVoice.Of("squirrel"), 0x904F12, 0xEEEEEE).MakeFallProof();
        TinyBird = Add<TinyBird>("tiny_bird", (type, level) => new TinyBird(level), 0.3f, 0.3f,
            MakeBirdVoice("tiny_bird", "chirp", "hurt"), 0x33AADD, 0x1188EE).MakeFallProof();
        ResourceManagerHelper.Get(ResourceType.ServerData).RegisterReloadListener(new RamQuest());
        MobSpawnPlacementsLocal.PlacementType[Penguin.GameType] = Anywhere;
        Animals.DwarfRabbit.DefineData(DwarfRabbit.GameType);
        Animals.QuestRam.DefineData(QuestRam.GameType);
        Animals.Raven.DefineData(Raven.GameType);
        Animals.TinyBird.DefineData(TinyBird.GameType);
    }

    private static MobVoice MakeBirdVoice(string bird, string call, string cry)
    {
        SoundEvent hurt = MobVoice.Sound(bird, cry);
        return new MobVoice { Ambient = MobVoice.Sound(bird, call), Hurt = hurt, Death = hurt };
    }

    private static MobKind Add<T>(string name, EntityType<T>.EntityFactory create, float width, float height,
        MobVoice voice, int shell, int spots) where T : Mob
    {
        return MobRegistry.Add(name, MobRegistry.Build(SpawnGroup.Creature, create, width, height), voice, shell,
            spots);
    }
}

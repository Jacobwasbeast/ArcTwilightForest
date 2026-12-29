using Arc.Api.Entity;

namespace ArcTwilightForest.Mobs.Monsters.Castle;

internal static class CastleMonsters
{
    internal static MobKind Adherent { get; private set; }
    internal static MobKind HarbingerCube { get; private set; }

    internal static void Register()
    {
        MobVoice voice = MobVoice.OfPlayer();
        Adherent = MobRegistry.Add("adherent",
            MobRegistry.Build<Adherent>(SpawnGroup.Monster, (type, level) => new Adherent(level), 0.8f, 2.2f), voice);
        HarbingerCube = MobRegistry.Add("harbinger_cube",
            MobRegistry.Build<HarbingerCube>(SpawnGroup.Monster, (type, level) => new HarbingerCube(level), 1.9f, 2.4f)
                .FireImmune(), voice);
    }
}

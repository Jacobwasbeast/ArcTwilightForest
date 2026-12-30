using Arc.Api.Entity;

namespace ArcTwilightForest.Mobs.Monsters.Giants;

internal static class GiantMonsters
{
    private const float Width = 2.4f;
    private const float Height = 7.2f;
    private const int Clothes = 0x211B52;
    private const int Iron = 0x9A9A9A;

    internal static MobKind Miner { get; private set; }
    internal static MobKind Armored { get; private set; }

    internal static void Register()
    {
        MobVoice voice = MobVoice.OfPlayer();
        Miner = MobRegistry.Add("giant_miner", MobRegistry.Build<GiantMiner>(SpawnGroup.Monster,
            (type, level) => new GiantMiner(level), Width, Height), voice, Clothes, Iron);
        Armored = MobRegistry.Add("armored_giant", MobRegistry.Build<ArmoredGiant>(SpawnGroup.Monster,
            (type, level) => new ArmoredGiant(level), Width, Height), voice, 0x239391, Iron);
    }
}

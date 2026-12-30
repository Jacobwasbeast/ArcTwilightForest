using Arc.Api.Entity;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Mobs.Monsters.Rising;

internal static class GraveMonsters
{
    private const int TrackedChunks = 16;

    internal static MobKind RisingZombie { get; private set; }

    internal static void Register()
    {
        RisingZombie = MobRegistry.Add("rising_zombie",
            MobRegistry.Build<RisingZombie>(SpawnGroup.Monster, (type, level) => new RisingZombie(level), 0.6f, 1.95f)
                .TrackRangeChunks(TrackedChunks),
            new MobVoice { Hurt = SoundEvents.ZombieHurt, Death = SoundEvents.ZombieDeath });
        Rising.RisingZombie.DefineData(RisingZombie.GameType);
    }
}

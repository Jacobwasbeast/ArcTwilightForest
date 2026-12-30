using ArcTwilightForest.Mobs.Bosses;
using ArcTwilightForest.Mobs.Bosses.Necromancy;
using ArcTwilightForest.Mobs.Monsters;
using ArcTwilightForest.Mobs.Monsters.Ice;
using ArcTwilightForest.Mobs.Monsters.Tome;
using ArcTwilightForest.Mobs.Monsters.Tower;
using ConsolesForever.Entities.Mobs.Animals;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Mobs;

internal static class ParrotVoices
{
    internal static void Register()
    {
        Teach(Imitation("alpha_yeti"), TwilightBosses.AlphaYeti.Mob, LairMonsters.Yeti);
        Teach(Imitation("carminite_golem"), TowerMonsters.Golem);
        Teach(Imitation("death_tome"), TomeMonsters.DeathTome);
        Teach(Imitation("hostile_wolf"), TwilightMonsters.HostileWolf, TwilightMonsters.MistWolf,
            TwilightMonsters.WinterWolf);
        Teach(Imitation("hydra"), TwilightBosses.Hydra.Mob);
        Teach(Imitation("ice_core"), IceMonsters.SnowGuardian, IceMonsters.StableCore, TwilightBosses.SnowQueen.Mob);
        Teach(Imitation("kobold"), TwilightMonsters.Kobold);
        Teach(Imitation("minotaur"), TwilightMonsters.Minotaur, TwilightBosses.Minoshroom.Mob);
        Teach(Imitation("mosquito"), TwilightMonsters.MosquitoSwarm);
        Teach(Imitation("naga"), TwilightBosses.Naga.Mob);
        Teach(Imitation("redcap"), LairMonsters.BlockChainGoblin, TwilightMonsters.Redcap,
            TwilightMonsters.RedcapSapper);
        Teach(Imitation("wraith"), TwilightMonsters.Wraith, TwilightBosses.KnightPhantom.Mob);
        Teach(SoundEvents.ParrotImitateSpider, TowerMonsters.Broodling, LairMonsters.FireBeetle,
            LairMonsters.HelmetCrab, LairMonsters.PinchBeetle, TwilightMonsters.HedgeSpider,
            TwilightMonsters.KingSpider, TwilightMonsters.SwarmSpider);
        Teach(SoundEvents.ParrotImitateGhast, TowerMonsters.Ghastguard, TowerMonsters.Ghastling,
            TwilightBosses.UrGhast.Mob);
        Teach(SoundEvents.ParrotImitateSlime, TwilightMonsters.MazeSlime, LairMonsters.SlimeBeetle);
        Teach(SoundEvents.ParrotImitateBlaze, TwilightBosses.Lich.Mob);
        Teach(SoundEvents.ParrotImitateZombie, TwilightLich.Minion);
        Teach(SoundEvents.ParrotImitateSkeleton, TwilightMonsters.SkeletonDruid);
        Teach(SoundEvents.ParrotImitateSilverfish, TowerMonsters.Borer);
    }

    private static SoundEvent Imitation(string mob) => MobVoice.Sound("parrot", "imitate." + mob);

    private static void Teach(SoundEvent sound, params MobKind[] kinds)
    {
        foreach (MobKind kind in kinds)
            Parrot.ImitatedSounds[kind.GameType] = sound;
    }
}

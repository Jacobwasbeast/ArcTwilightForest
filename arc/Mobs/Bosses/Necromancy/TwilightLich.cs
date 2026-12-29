using Arc.Api.Entity;
using ArcTwilightForest.Projectiles;
using ConsolesForever.Entities.Mobs.Bosses;
using ConsolesForever.Sounds;
using GameEntityType = ConsolesForever.Entities.EntityType;
namespace ArcTwilightForest.Mobs.Bosses.Necromancy;

internal static class TwilightLich
{
    private const int Range = 150;
    private const int BoltUpdates = 2;
    private const int BombUpdates = 3;
    private const float MinionWidth = 0.6f;
    private const float MinionHeight = 1.95f;

    internal static MobKind Minion { get; private set; }
    internal static EntityType<LichBolt> BoltType { get; private set; }
    internal static EntityType<LichBomb> BombType { get; private set; }
    internal static BossBarColor ShieldedTint { get; private set; }
    internal static BossBarColor MinionsTint { get; private set; }
    internal static SoundEvent Shoot { get; private set; }
    internal static SoundEvent Teleport { get; private set; }
    internal static SoundEvent PopMob { get; private set; }
    internal static SoundEvent ShadowHurt { get; private set; }
    internal static SoundEvent MinionSummon { get; private set; }

    internal static void Register()
    {
        ShieldedTint = BossTints.Add(0xFFD800);
        MinionsTint = BossTints.Add(0xBE23FF);
        Shoot = MobVoice.Sound("lich", "shoot");
        Teleport = MobVoice.Sound("lich", "teleport");
        PopMob = MobVoice.Sound("lich", "pop_mob");
        ShadowHurt = MobVoice.Sound("lich_clone", "hurt");
        MinionSummon = MobVoice.Sound("minion", "summon");
        BoltType = TwilightProjectiles.Add<LichBolt>("lich_bolt", (type, level) => new LichBolt(level),
            TwilightProjectiles.SmallWidth, Range, BoltUpdates);
        BombType = TwilightProjectiles.Add<LichBomb>("lich_bomb", (type, level) => new LichBomb(level),
            TwilightProjectiles.SmallWidth, Range, BombUpdates);
        Minion = MobRegistry.Add("lich_minion",
            MobRegistry.Build<LichMinion>(SpawnGroup.Monster, (type, level) => new LichMinion(level), MinionWidth,
                MinionHeight).ParentType(GameEntityType.Zombie), MobVoice.Of("minion", true));
        Lich.DefineData(TwilightBosses.Lich.Mob.GameType);
    }
}

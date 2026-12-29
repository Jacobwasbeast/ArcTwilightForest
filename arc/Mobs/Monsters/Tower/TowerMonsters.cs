using Arc.Api.Entity;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcTwilightForest.Building;
using ConsolesForever.Blocks;
using ConsolesForever.Sounds;
using GameEntityType = ConsolesForever.Entities.EntityType;

namespace ArcTwilightForest.Mobs.Monsters.Tower;

internal static class TowerMonsters
{
    private const ulong FlyingEnemy = GameEntityType.FlyingMob | GameEntityType.Enemy;
    private const float WoodHardness = 2.0f;
    private const float WoodResistance = 6.0f;

    internal static MobKind Broodling { get; private set; }
    internal static MobKind Golem { get; private set; }
    internal static MobKind Ghastguard { get; private set; }
    internal static MobKind Ghastling { get; private set; }
    internal static MobKind Borer { get; private set; }
    internal static SoundEvent GolemPunch { get; private set; }
    internal static SoundEvent GhastguardWarn { get; private set; }
    internal static SoundEvent GhastguardShoot { get; private set; }
    internal static SoundEvent GhastlingWarn { get; private set; }
    internal static SoundEvent GhastlingShoot { get; private set; }
    internal static Block Towerwood { get; private set; }
    internal static Block InfestedTowerwood { get; private set; }

    internal static void Register()
    {
        Towerwood = TwilightRegistry.FindBlock("towerwood");
        InfestedTowerwood = BuildingBlocks.Add("infested_towerwood", new InfestedTowerwoodBlock(),
            ArcBlockSettings.Of(Material.Wood, MaterialColor.ColorOrange).Strength(WoodHardness, WoodResistance)
                .Sounds(SoundType.Wood).BreakByTool(ArcToolTags.Axes));
        GolemPunch = MobVoice.Sound("carminite_golem", "attack");
        GhastguardWarn = MobVoice.Sound("carminite_ghastguard", "warn");
        GhastguardShoot = MobVoice.Sound("carminite_ghastguard", "shoot");
        GhastlingWarn = MobVoice.Sound("carminite_ghastling", "warn");
        GhastlingShoot = MobVoice.Sound("carminite_ghastling", "shoot");
        Broodling = MobRegistry.Add("carminite_broodling",
            MobRegistry.Build<CarminiteBroodling>(SpawnGroup.Monster, (type, level) => new CarminiteBroodling(level),
                0.7f, 0.5f).ParentType(GameEntityType.Spider),
            MobVoice.Of("carminite_broodling", true), 0x343C14, 0xBAEE02);
        Golem = MobRegistry.Add("carminite_golem",
            MobRegistry.Build<CarminiteGolem>(SpawnGroup.Monster, (type, level) => new CarminiteGolem(level), 1.4f,
                2.9f), new MobVoice
            {
                Hurt = MobVoice.Sound("carminite_golem", "hurt"),
                Death = MobVoice.Sound("carminite_golem", "death"),
                Step = MobVoice.Sound("carminite_golem", "step")
            }, 0x6B3D20, 0xE2DDDA).MakeFallProof();
        Ghastguard = MobRegistry.Add("carminite_ghastguard",
            MobRegistry.Build<CarminiteGhastguard>(SpawnGroup.Monster, (type, level) => new CarminiteGhastguard(level),
                4.0f, 6.0f).FireImmune().ParentType(FlyingEnemy),
            MobVoice.Of("carminite_ghastguard"), 0xBCBCBC, 0xB77878);
        CarminiteGhastguard.DefineData();
        Ghastling = MobRegistry.Add("carminite_ghastling",
            MobRegistry.Build<CarminiteGhastling>(SpawnGroup.Monster, (type, level) => new CarminiteGhastling(level),
                1.1f, 1.5f).FireImmune().ParentType(FlyingEnemy),
            MobVoice.Of("carminite_ghastling"), 0xBCBCBC, 0xA74343);
        Borer = MobRegistry.Add("towerwood_borer",
            MobRegistry.Build<TowerwoodBorer>(SpawnGroup.Monster, (type, level) => new TowerwoodBorer(level), 0.4f,
                0.3f), MobVoice.Of("towerwood_borer", true), 0x5D2B21, 0xACA03A);
    }
}

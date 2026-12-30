using Arc.Api.Entity;
using Arc.Api.ObjectBuilder;
using ConsolesForever.Core;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Mobs.Monsters.Ice;

internal static class IceMonsters
{
    private const float CoreHeight = 1.8f;

    private static GuardianOutfit[] s_outfits;

    internal static MobKind IceCrystal { get; private set; }
    internal static MobKind SnowGuardian { get; private set; }
    internal static MobKind StableCore { get; private set; }
    internal static MobKind UnstableCore { get; private set; }
    internal static SoundEvent CoreShoot { get; private set; }
    internal static ParticleType Flake { get; private set; }

    internal static void Register()
    {
        MobVoice core = MobVoice.Of("ice");
        CoreShoot = MobVoice.Sound("ice", "shoot");
        Flake = TwilightRegistry.AddParticle("snow_guardian");
        IceCrystal = Add("ice_crystal", MobRegistry.Build<IceCrystal>(SpawnGroup.Monster,
            (type, level) => new IceCrystal(level), 0.6f, CoreHeight), core, 0xDCE9FE, 0xADCAFB);
        StableCore = Add("stable_ice_core", MobRegistry.Build<StableIceCore>(SpawnGroup.Monster,
            (type, level) => new StableIceCore(level), 0.8f, CoreHeight), core, 0xA1BFF3, 0x7000F8);
        UnstableCore = Add("unstable_ice_core", MobRegistry.Build<UnstableIceCore>(SpawnGroup.Monster,
            (type, level) => new UnstableIceCore(level), 0.8f, CoreHeight), core, 0x9AACF5, 0x9B0FA5);
        SnowGuardian = Add("snow_guardian", MobRegistry.Build<SnowGuardian>(SpawnGroup.Monster,
                (type, level) => new SnowGuardian(level), 0.6f, CoreHeight), MobVoice.Of("snow_guardian", false, -0.2f),
            0xD3E7BC, 0xFEFEFE);
        StainedBlast.Register();
        s_outfits = new[]
        {
            new GuardianOutfit("ironwood", "ironwood"), new GuardianOutfit("steeleaf", "steeleaf"),
            new GuardianOutfit("knightmetal", "knightmetal"), new GuardianOutfit("knightmetal", "arctic")
        };
    }

    internal static GuardianOutfit GetOutfit(int index) => s_outfits[index];

    private static MobKind Add<T>(string name, ArcEntityTypeBuilder<T> builder, MobVoice voice, int shell, int spots)
        where T : Mob => MobRegistry.Add(name, builder, voice, shell, spots).MakeFallProof();
}

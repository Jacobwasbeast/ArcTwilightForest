using Arc.Api.Particles;
using ConsolesForever.Core;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Mobs.Bosses.DarkTower;

internal static class TwilightGhast
{
    internal static ParticleType Tear { get; private set; }
    internal static SoundEvent Shoot { get; private set; }
    internal static SoundEvent Tantrum { get; private set; }
    internal static SoundEvent Warn { get; private set; }
    internal static SoundEvent TearBreak { get; private set; }

    internal static void Register()
    {
        Tear = TwilightRegistry.AddParticle("boss_tear");
        Shoot = MobVoice.Sound("ur_ghast", "shoot");
        Tantrum = MobVoice.Sound("ur_ghast", "tantrum");
        Warn = MobVoice.Sound("ur_ghast", "warn");
        TearBreak = MobVoice.Sound("tear", "break");
        UrGhast.DefineData(TwilightBosses.UrGhast.Mob.GameType);
    }
}

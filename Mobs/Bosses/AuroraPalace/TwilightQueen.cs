using ConsolesForever.Core;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Mobs.Bosses.AuroraPalace;

internal static class TwilightQueen
{
    internal static ParticleType Beam { get; private set; }
    internal static SoundEvent Attack { get; private set; }
    internal static SoundEvent Break { get; private set; }

    internal static void Register()
    {
        Beam = TwilightRegistry.AddParticle("ice_beam");
        Attack = MobVoice.Sound("snow_queen", "attack");
        Break = MobVoice.Sound("snow_queen", "break");
        SnowQueen.DefineData(TwilightBosses.SnowQueen.Mob.GameType);
    }
}

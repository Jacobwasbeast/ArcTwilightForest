using Arc.Api.Entity;
using ArcTwilightForest.Projectiles;

namespace ArcTwilightForest.Mobs.Bosses.YetiLair;

internal static class TwilightYeti
{
    private const float IceSize = 1.0f;
    private const int IceRange = 80;
    private const int IceUpdates = 3;

    internal static EntityType<FallingIce> IceType { get; private set; }

    internal static void Register()
    {
        YetiLairSounds.Register();
        IceType = TwilightProjectiles.Add<FallingIce>("falling_ice", (type, level) => new FallingIce(level), IceSize,
            IceRange, IceUpdates);
        FallingIce.DefineData();
        AlphaYeti.DefineData(TwilightBosses.AlphaYeti.Mob.GameType);
    }
}

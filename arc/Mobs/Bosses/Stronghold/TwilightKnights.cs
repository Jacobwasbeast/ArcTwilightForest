using Arc.Api.Entity;
using ArcTwilightForest.Projectiles;

namespace ArcTwilightForest.Mobs.Bosses.Stronghold;

internal static class TwilightKnights
{
    private const int WeaponRange = 80;
    private const int WeaponUpdates = 3;

    internal static EntityType<ThrownWeapon> WeaponType { get; private set; }

    internal static void Register()
    {
        KnightSounds.Register();
        WeaponType = TwilightProjectiles.Add<ThrownWeapon>("thrown_wep", (type, level) => new ThrownWeapon(level),
            ThrownWeapon.Width, WeaponRange, WeaponUpdates);
        ThrownWeapon.DefineData();
        KnightPhantom.DefineData(TwilightBosses.KnightPhantom.Mob.GameType);
    }
}

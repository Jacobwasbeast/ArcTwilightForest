using Arc.Api.Entity;
using ArcTwilightForest.Projectiles;

namespace ArcTwilightForest.Mobs.Bosses.HydraLair;

internal static class TwilightHydra
{
    private const int MortarRange = 150;
    private const int MortarUpdates = 3;

    internal static EntityType<HydraMortar> MortarType { get; private set; }

    internal static void Register()
    {
        HydraSounds.Register();
        MortarType = TwilightProjectiles.Add<HydraMortar>("hydra_mortar", (type, level) => new HydraMortar(level),
            HydraMortar.Width, MortarRange, MortarUpdates);
        Hydra.DefineData(TwilightBosses.Hydra.Mob.GameType);
    }
}

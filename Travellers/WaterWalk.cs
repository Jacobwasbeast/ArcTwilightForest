using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Liquids;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Server.Levels;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Travellers;

internal static class WaterWalk
{
    private const double DeepestStand = 0.4;
    private const double Surface = 8.0 / 9.0;
    private const double Full = 1.0;
    private const int JumpDelay = 10;
    private const int SplashEvery = 3;
    private const double SlowestSplash = 0.01;
    private const double SplashLift = 0.5;

    internal static bool Holds(LivingEntity wearer, Material fluid) =>
        fluid == Material.Water && !wearer.IsSneaking() && Upgrades.WaterWalk.IsWorking(wearer) &&
        FindDepth(wearer) < DeepestStand;

    internal static bool Leaps(LivingEntity wearer)
    {
        if (!wearer.OnGround || !Holds(wearer, Material.Water))
            return false;
        if (wearer.NoJumpDelay > 0)
            return true;
        wearer.JumpFromGround();
        wearer.NoJumpDelay = JumpDelay;
        return true;
    }

    internal static void Splash(Player player, double movedX, double movedZ)
    {
        if (player.TickCount % SplashEvery != 0 || !player.IsInWater() ||
            movedX * movedX + movedZ * movedZ < SlowestSplash * SlowestSplash || !Holds(player, Material.Water))
            return;
        Random random = player.Level.Random;
        ((ServerLevel)player.Level).SendParticles(ParticleType.ParticleSplash, false,
            player.X + (random.NextDouble() - 0.5) * player.BbWidth, player.Y + DeepestStand,
            player.Z + (random.NextDouble() - 0.5) * player.BbWidth, 0, -movedX, SplashLift, -movedZ, 1.0f, null);
    }

    private static double FindDepth(LivingEntity wearer)
    {
        Level level = wearer.Level;
        var feet = new BlockPos(wearer.X, wearer.Y, wearer.Z);
        if (level.GetBlockState(feet).GetMaterial() != Material.Water)
            return 0.0;
        double surface = level.GetBlockState(feet.Above()).GetMaterial() == Material.Water ? Full : Surface;
        return feet.Y + surface - wearer.Y;
    }
}

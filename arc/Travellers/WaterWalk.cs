using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Liquids;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Travellers;

internal static class WaterWalk
{
    private const double DeepestStand = 0.4;
    private const double Surface = 8.0 / 9.0;
    private const double Full = 1.0;
    private const int JumpDelay = 10;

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

using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Gear;

internal static class Parrying
{
    private const int LongestTicks = 40;

    internal static LivingEntity FindBlocker(Entity projectile, HitResult hit)
    {
        return !projectile.Level.IsClientSide && hit.Entity is LivingEntity target && target.IsBlocking() &&
               target.GetTicksUsingItem() <= LongestTicks
            ? target
            : null;
    }

    internal static void Deflect(Entity projectile, LivingEntity blocker)
    {
        Vec3 aim = blocker.GetLookAngle();
        projectile.Xd = aim.X;
        projectile.Yd = aim.Y;
        projectile.Zd = aim.Z;
        projectile.HurtMarked = true;
    }
}

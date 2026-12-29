using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;

namespace ArcTwilightForest.Mobs;

internal static class SightLine
{
    private const double Height = 0.25;

    internal static bool IsPrey(Entity entity)
    {
        return entity is LivingEntity && entity.IsAlive() &&
               !(entity is Player player && (player.Abilities.Instabuild || player.IsSpectator()));
    }

    internal static Entity FindPrey(Mob mob, double range, AABB area)
    {
        Vec3 look = mob.GetViewVector(1.0f);
        Vec3 from = Vec3.NewTemp(mob.X, mob.Y + Height, mob.Z);
        Vec3 to = Vec3.NewTemp(mob.X + look.X * range, mob.Y + Height + look.Y * range, mob.Z + look.Z * range);
        Entity nearest = null;
        double shortest = double.MaxValue;
        foreach (Entity entity in mob.Level.GetEntities(mob, area, null))
        {
            if (!entity.IsPickable() || !IsPrey(entity))
                continue;
            AABB box = entity.BoundingBox.Grow(entity.GetPickRadius());
            double distance = box.Contains(from)
                ? 0.0
                : box.Clip(from, to)?.Location.DistanceToSqr(from) ?? double.MaxValue;
            if (distance >= shortest)
                continue;
            nearest = entity;
            shortest = distance;
        }

        return nearest;
    }
}

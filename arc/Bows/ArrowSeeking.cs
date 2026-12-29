using System;
using System.Collections.Generic;
using ArcTwilightForest.Geometry;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Mobs.Animals;
using ConsolesForever.Entities.Mobs.Monsters;

namespace ArcTwilightForest.Bows;

internal static class ArrowSeeking
{
    private const double Distance = 5.0;
    private const double Angle = Math.PI / 6.0;

    internal static Entity Find(SeekerArrow arrow, Entity owner, Vector3d course, double threshold)
    {
        List<Entity> around = arrow.Level.GetEntitiesOfClass(typeof(LivingEntity), GetView(arrow, course));
        foreach (Entity entity in around)
            if (owner != null && entity is Monster angry && angry.GetTarget() == owner)
                return angry;
        foreach (Entity entity in around)
            if (entity is Monster and not INeutralMob && ((LivingEntity)entity).CanSee(arrow))
                return entity;
        Entity closest = null;
        double best = threshold;
        foreach (Entity entity in around)
        {
            if (entity == owner || !((LivingEntity)entity).CanSee(arrow) || IsPetOf(entity, owner))
                continue;
            double match = Vector3d.Dot(course.Normalize(), GetPath(arrow, entity).Normalize());
            if (match <= best)
                continue;
            best = match;
            closest = entity;
        }

        return closest;
    }

    internal static Vector3d GetPath(Entity arrow, Entity target) =>
        new(target.X - arrow.X, target.Y + target.GetEyeHeight() - arrow.Y, target.Z - arrow.Z);

    private static bool IsPetOf(Entity entity, Entity owner) =>
        owner != null && entity is TamableAnimal pet && pet.GetOwner() == owner;

    private static AABB GetView(Entity arrow, Vector3d course)
    {
        Vector3d reach = course * Distance;
        Vector3d left = Turn(reach, Angle);
        Vector3d right = Turn(reach, -Angle);
        return AABB.NewTemp(arrow.X + Math.Min(0.0, Math.Min(left.X, right.X)),
            arrow.Y + Math.Min(0.0, reach.Y) - Distance / 2.0,
            arrow.Z + Math.Min(0.0, Math.Min(left.Z, right.Z)),
            arrow.X + Math.Max(0.0, Math.Max(left.X, right.X)),
            arrow.Y + Math.Max(0.0, reach.Y) + Distance / 2.0,
            arrow.Z + Math.Max(0.0, Math.Max(left.Z, right.Z)));
    }

    private static Vector3d Turn(Vector3d vector, double angle)
    {
        double cos = Math.Cos(angle);
        double sin = Math.Sin(angle);
        return new Vector3d(vector.X * cos + vector.Z * sin, vector.Y, vector.Z * cos - vector.X * sin);
    }
}

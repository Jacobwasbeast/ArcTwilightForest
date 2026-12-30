using System;
using ArcTwilightForest.Geometry;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Server.Levels;

namespace ArcTwilightForest.Scepters;

internal static class ShieldShards
{
    private const int Count = 16;
    private const double ChestHeight = 0.65;
    private const double Distance = 0.55;
    private const double Size = 0.85;
    private const double Speed = 0.5;

    internal static void Scatter(DamageSource source, LivingEntity entity)
    {
        if (entity.Level is not ServerLevel level)
            return;
        var chest = new Vector3d(entity.X, entity.Y + entity.BbHeight * ChestHeight, entity.Z);
        Vector3d side = FindSide(source, entity);
        Vector3d centre = chest + side * Distance;
        for (int i = 0; i < Count; ++i)
        {
            double across = Size * (entity.Random.NextDouble() - 0.5);
            double x = side.Z * across;
            double y = Size * (entity.Random.NextDouble() - 0.5);
            double z = -side.X * across;
            level.SendParticles(TwilightScepters.ShieldShard, false, centre.X + x, centre.Y + y, centre.Z + z, 0,
                x, y, z, Speed, Array.Empty<int>());
        }
    }

    private static Vector3d FindSide(DamageSource source, LivingEntity entity)
    {
        Entity attacker = source.GetEntity() ?? source.GetDirectEntity();
        if (attacker == null)
            return new Vector3d(0.0, 0.0, 0.0);
        var way = new Vector3d(attacker.X - entity.X, 0.0, attacker.Z - entity.Z);
        return way.Length > 0.0 ? way.Normalize() : way;
    }
}

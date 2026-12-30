using System.Collections.Generic;
using Arc.Api.Entity.Event;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs.Mounts;

internal static class HostileGrip
{
    internal static void Register() => ServerLivingEntityEvents.AllowDamage.Register(AllowDamage);

    internal static bool IsHeld(Player player)
    {
        return player.IsAlive() && !player.Abilities.Invulnerable && player.GetVehicle() is LivingEntity vehicle and
            IHostileMount && vehicle.IsAlive();
    }

    internal static bool Snatch(Mob captor, Entity victim)
    {
        if (victim.GetVehicle() is { } vehicle && MobTag.ObstructingRides.Contains(vehicle))
            return false;
        victim.StopRiding();
        return victim.StartRiding(captor, true);
    }

    internal static void Seat(Mob captor, Entity victim)
    {
        var mount = (IHostileMount)captor;
        float yaw = captor.YBodyRot * Mth.DegToRad;
        victim.SetPos(captor.X - Mth.Sin(yaw) * mount.SeatReach,
            captor.Y + mount.SeatHeight + victim.GetRidingHeight(), captor.Z + Mth.Cos(yaw) * mount.SeatReach);
    }

    internal static Entity GetVictim(Mob captor)
    {
        List<System.WeakReference<Entity>> passengers = captor.GetPassengers();
        return passengers.Count > 0 ? passengers[0].LockRef() : null;
    }

    private static bool AllowDamage(LivingEntity entity, DamageSource source, float amount) =>
        source != DamageSource.InWall || entity is not Player player || !IsHeld(player);
}

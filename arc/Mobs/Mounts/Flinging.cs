using Arc.Api.Attachments;
using Arc.Api.Entity.Event;
using Arc.Api.Event.Lifecycle;
using ArcTwilightForest.Combat;
using ArcTwilightForest.Geometry;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Server.Levels;

namespace ArcTwilightForest.Mobs.Mounts;

internal static class Flinging
{
    internal const int Cooldown = 200;
    private const int Airborne = 5;
    private const double Reach = 2.0;
    private const double Lift = 0.9;

    private static AttachmentType<Fling> s_fling;

    internal static void Register()
    {
        s_fling = AttachmentRegistry.Create<Fling>(TwilightRegistry.Id("fling")).Register();
        ServerLivingEntityEvents.AllowDamage.Register(BlameThrower);
        ServerTickEvents.EndWorldTick.Register(Tick);
    }

    internal static bool IsReady(LivingEntity victim)
    {
        Fling fling = victim is Player ? victim.Attachments().Get(s_fling) : null;
        return fling == null || victim.Level.GetGameTime() >= fling.Time + Cooldown;
    }

    internal static void Launch(Mob thrower, Entity victim)
    {
        Vec3 look = thrower.GetLookAngle();
        var push = new Vector3d(look.X * Reach, Lift, look.Z * Reach);
        victim.StopRiding();
        if (victim is Player)
            victim.Attachments().Set(s_fling, new Fling(thrower, push, thrower.Level.GetGameTime()));
        else
            Push(victim, push);
    }

    private static void Push(Entity victim, Vector3d push)
    {
        victim.Push(push.X, push.Y, push.Z);
        victim.HurtMarked = true;
    }

    private static void Tick(ServerLevel level)
    {
        foreach (Player player in level.Players)
        {
            if (player.Attachments().Get(s_fling) is not { Thrower: not null } fling)
                continue;
            long age = level.GetGameTime() - fling.Time;
            if (!fling.HasLaunched)
            {
                Push(player, fling.Push);
                fling.HasLaunched = true;
            }
            else if (age > Airborne && (player.OnGround || player.IsInWater()))
                fling.Thrower = null;
        }
    }

    private static bool BlameThrower(LivingEntity entity, DamageSource source, float amount)
    {
        if (source != DamageSource.Fall || entity is not Player ||
            entity.Attachments().Get(s_fling) is not { Thrower: not null } fling)
            return true;
        entity.Hurt(ForestStrike.Yeet(fling.Thrower), amount);
        return false;
    }
}

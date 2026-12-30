using Arc.Api.Attachments;
using Arc.Api.Entity.Event;
using Arc.Api.Event.Lifecycle;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Players;
using ConsolesForever.Server.Levels;

namespace ArcTwilightForest.Trinkets;

internal static class FeatherFall
{
    private static AttachmentType<bool> s_falling;

    internal static void Register()
    {
        s_falling = AttachmentRegistry.Create<bool>(TwilightRegistry.Id("feather_fan_falling"))
            .Synced((buffer, value) => buffer.WriteBoolean(value), buffer => buffer.ReadBoolean()).Register();
        ServerLivingEntityEvents.AllowDamage.Register(AllowDamage);
        ServerTickEvents.EndWorldTick.Register(Tick);
    }

    internal static bool IsActive(Entity entity) => entity.Attachments().Has(s_falling);

    internal static void Begin(Player player) => player.Attachments().Set(s_falling, true);

    private static bool AllowDamage(LivingEntity entity, DamageSource source, float amount) =>
        source != DamageSource.Fall || !IsActive(entity);

    private static void Tick(ServerLevel level)
    {
        foreach (Player player in level.Players)
        {
            if (!IsActive(player))
                continue;
            player.FallDistance = 0.0f;
            if (player.OnGround || player.IsInWater())
                player.Attachments().Remove(s_falling);
        }
    }
}

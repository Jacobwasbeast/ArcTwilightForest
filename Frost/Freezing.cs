using Arc.Api.Attachments;
using Arc.Api.Util;
using ArcTwilightForest.Combat;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Frost;

internal static class Freezing
{
    private const int HurtInterval = 40;
    private const float Damage = 1.0f;
    private const float FireproofDamage = 5.0f;

    private static AttachmentType<ColdBuildUp> s_cold;

    internal static void Register()
    {
        s_cold = AttachmentRegistry.Create<ColdBuildUp>(new Identifier(TwilightForestMod.Id, "cold"))
            .InitialValue(() => new ColdBuildUp()).Register();
    }

    internal static void Tick(LivingEntity entity, int level)
    {
        if (!Chill.CanFreeze(entity))
            return;
        ColdBuildUp cold = entity.Attachments().GetOrCreate(s_cold);
        cold.Add(1 + level, entity.TickCount);
        if (cold.IsFrozen && entity.TickCount % HurtInterval == 0)
            entity.Hurt(TwilightDamage.Freeze, entity.IsFireImmune() ? FireproofDamage : Damage);
    }
}

using Arc.Api.Entity.Event;
using Arc.Api.Registries;
using Arc.Api.Tags;
using Arc.Api.Util;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Effects;

namespace ArcTwilightForest.Frost;

internal static class TwilightFrost
{
    private static readonly Tag<Identifier> s_immune =
        TagRegistry.EntityType(new Identifier(TwilightForestMod.Id + ":freeze_immune"));

    internal static MobEffect Frosted { get; private set; }
    internal static ParticleType Snow { get; private set; }
    internal static ParticleType Warning { get; private set; }
    internal static ParticleType LongWarning { get; private set; }

    internal static void Register()
    {
        Frosted = Registry.Register(Registry.StatusEffects, TwilightForestMod.Id + ":frosted", new FrostedEffect());
        Snow = TwilightRegistry.AddParticle("snow");
        Warning = TwilightRegistry.AddParticle("snow_warning");
        LongWarning = TwilightRegistry.AddParticle("extended_snow_warning");
        Freezing.Register();
        ServerLivingEntityEvents.AllowDamage.Register(Thaw);
    }

    internal static bool IsImmune(LivingEntity entity) => s_immune.Contains(new Identifier(entity.GetEncodeId()));

    private static bool Thaw(LivingEntity entity, DamageSource source, float amount)
    {
        if (!source.Fire)
            return true;
        MobEffectInstance frost = entity.GetEffect(Frosted);
        if (frost == null)
            return true;
        int level = frost.Amplifier - 1;
        int ticks = frost.Duration;
        entity.RemoveEffect(Frosted);
        if (level >= 0)
            entity.AddEffect(new MobEffectInstance(Frosted, ticks, level), null);
        return true;
    }
}

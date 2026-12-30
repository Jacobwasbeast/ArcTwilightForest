using Arc;
using ArcTwilightForest.Gear;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Items;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(LivingEntity))]
public static class WeaponDamageHooks
{
    [Inject("Hurt", At.Head)]
    public static void Striking(LivingEntity self, ref DamageSource source, ref float damage, ref CallbackInfo ci,
        ref bool result)
    {
        if (self.Level.IsClientSide || source.GetDirectEntity() is not LivingEntity attacker)
            return;
        Item weapon = attacker.GetMainHandItem().GetItem();
        if (weapon is ISourcedItem sourced)
            source = sourced.GetSource(attacker);
        if (weapon is IStrikingItem striking)
            damage = striking.Strengthen(attacker, self, damage);
    }
}

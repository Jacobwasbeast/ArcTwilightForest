using Arc;
using ArcTwilightForest.Gear;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;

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
        if (attacker.GetMainHandItem().GetItem() is IStrikingItem weapon)
            damage = weapon.Strengthen(attacker, self, damage);
    }
}

using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Items.Enchantments;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs;

internal static class MobStrike
{
    private const double RecoilSpeed = 0.6;
    private const float KnockbackStrength = 0.5f;
    private const double Reach = 0.83;

    internal static bool IsInReach(Mob attacker, Entity victim) =>
        attacker.BoundingBox.Grow(Reach, 0.0, Reach).Intersects(victim.BoundingBox);

    internal static bool Hit(Mob attacker, Entity victim, DamageSource source, SoundEvent fling)
    {
        float damage = (float)attacker.GetAttribute(SharedMonsterAttributes.AttackDamage).GetValue();
        float knockback = (float)attacker.GetAttribute(SharedMonsterAttributes.AttackKnockback).GetValue();
        var living = victim as LivingEntity;
        if (living != null)
        {
            damage += EnchantmentHelper.GetDamageBonus(attacker.GetMainHandItem(), living);
            knockback += EnchantmentHelper.GetKnockbackBonus(attacker, living);
        }

        if (!victim.Hurt(source, damage))
            return false;
        if (living != null && knockback > 0.0f)
        {
            if (fling != null)
                attacker.PlaySound(fling, 1.0f, 1.0f);
            float yaw = attacker.YRot * Mth.DegToRad;
            living.Knockback(attacker, knockback * KnockbackStrength, Mth.Sin(yaw), -Mth.Cos(yaw));
            attacker.Xd *= RecoilSpeed;
            attacker.Zd *= RecoilSpeed;
        }

        attacker.DoEnchantDamageEffects(attacker, victim);
        return true;
    }
}

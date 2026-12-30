using ArcTwilightForest.Sounds;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Items;
using ConsolesForever.Server.Players;

namespace ArcTwilightForest.Charms;

internal static class LifeCharm
{
    private const float LesserHealth = 8.0f;
    private const int LesserTicks = 100;
    private const int GreaterTicks = 600;
    private const int GreaterHealing = 3;

    internal static bool AllowDeath(LivingEntity entity, DamageSource source, float amount)
    {
        if (entity is not ServerPlayer player || player.Abilities.Instabuild)
            return true;
        ItemInstance charm = CharmPouch.Take(player, TwilightCharms.GreaterLife);
        if (!charm.IsEmpty())
        {
            player.SetHealth(player.GetMaxHealth());
            player.AddEffect(new MobEffectInstance(MobEffects.Regeneration, GreaterTicks, GreaterHealing), null);
            player.AddEffect(new MobEffectInstance(MobEffects.DamageResistance, GreaterTicks), null);
            player.AddEffect(new MobEffectInstance(MobEffects.FireResistance, GreaterTicks), null);
        }
        else
        {
            charm = CharmPouch.Take(player, TwilightCharms.LesserLife);
            if (charm.IsEmpty())
                return true;
            player.SetHealth(LesserHealth);
            player.AddEffect(new MobEffectInstance(MobEffects.Regeneration, LesserTicks), null);
        }

        CharmNotice.Send(player, charm, TwilightSounds.CharmLife);
        return false;
    }
}

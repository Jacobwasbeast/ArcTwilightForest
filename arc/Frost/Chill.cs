using ConsolesForever.Entities;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Combat;
using ConsolesForever.Server.Levels;

namespace ArcTwilightForest.Frost;

internal static class Chill
{
    private const int SnowCount = 20;
    private const float Half = 0.5f;

    internal static void Apply(LivingEntity victim, int ticks, int level)
    {
        if (!CanFreeze(victim) || victim is Player { Abilities.Instabuild: true })
            return;
        victim.AddEffect(new MobEffectInstance(TwilightFrost.Frosted, ticks, level), null);
    }

    internal static bool CanFreeze(LivingEntity victim)
    {
        if (TwilightFrost.IsImmune(victim))
            return false;
        foreach (ItemInstance worn in victim.GetArmorSlots().Items)
        {
            if (worn.GetItem() is ArmorItem armour && armour.Material == ArmorMaterial.Leather)
                return false;
        }

        return true;
    }

    internal static void ShowSnow(LivingEntity target)
    {
        if (target.Level is not ServerLevel level)
            return;
        level.SendParticles(TwilightFrost.Snow, false, target.X, target.Y + target.BbHeight * Half, target.Z, SnowCount,
            target.BbWidth * Half, target.BbHeight * Half, target.BbWidth * Half, 0.0, System.Array.Empty<int>());
    }
}

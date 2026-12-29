using System;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Effects;

namespace ArcTwilightForest.Travellers;

internal static class HighJump
{
    private const int Strength = 2;
    private const float LiftPerStrength = 0.1f;

    internal static float FindLift(LivingEntity wearer) => FindSafety(wearer) * LiftPerStrength;

    internal static int FindSafety(LivingEntity wearer)
    {
        if (!TravellersItem.IsWorn(wearer, TravellersGear.Wings))
            return 0;
        MobEffectInstance potion = wearer.GetEffect(MobEffects.Jump);
        return potion == null ? Strength : Math.Max(0, Strength - potion.Amplifier - 1);
    }
}

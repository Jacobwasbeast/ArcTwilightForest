using ConsolesForever.Entities;

namespace ArcTwilightForest.Gear;

internal static class FieryStrike
{
    private const int FirstSeconds = 1;
    private const int BurnSeconds = 15;

    internal static void Heat(LivingEntity target)
    {
        if (!target.IsFireImmune())
            target.SetSecondsOnFire(FirstSeconds);
    }

    internal static void Burn(LivingEntity target)
    {
        if (!target.Level.IsClientSide && !target.IsFireImmune())
            target.SetSecondsOnFire(BurnSeconds);
    }
}

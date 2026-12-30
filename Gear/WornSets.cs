using ArcTwilightForest.Frost;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Items;

namespace ArcTwilightForest.Gear;

internal static class WornSets
{
    private const int FirePerPiece = 5;
    private const int FireRoll = 25;
    private const int ChillTicksPerPiece = 5;

    internal static void Answer(LivingEntity wearer, DamageSource source, float damage, float taken, bool blocked)
    {
        if (damage <= 0.0f || source.GetEntity() is not LivingEntity attacker)
            return;
        int fire = Count(wearer, ArmourMetal.Fiery) * FirePerPiece;
        if (fire > 0 && !attacker.IsFireImmune() && wearer.Level.Random.NextInt(FireRoll) < fire)
            attacker.SetSecondsOnFire(fire / 2);
        int chill = Count(wearer, ArmourMetal.Yeti);
        if (chill > 0)
            Chill.Apply(attacker, (chill + 1) * ChillTicksPerPiece, chill);
    }

    private static int Count(LivingEntity wearer, ArmourMetal metal)
    {
        int pieces = 0;
        foreach (ItemInstance worn in wearer.GetArmorSlots().Items)
        {
            if (worn.GetItem() is ForestArmourItem armour && armour.Metal == metal)
                ++pieces;
        }

        return pieces;
    }
}

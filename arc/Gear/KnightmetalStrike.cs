using ArcTwilightForest.Combat;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcTwilightForest.Gear;

internal static class KnightmetalStrike
{
    private const int Bonus = 2;

    internal static float AgainstArmour(LivingEntity target, float damage)
    {
        if (target.GetArmorValue() <= 0)
            return damage;
        MagicSparkles.Show(target);
        float cover = CoverOf(target);
        return damage + (cover > 0.0f ? (int)(Bonus * cover) : Bonus);
    }

    internal static float AgainstSkin(LivingEntity target, float damage)
    {
        if (target.GetArmorValue() != 0)
            return damage;
        MagicSparkles.Show(target);
        return damage + Bonus;
    }

    private static float CoverOf(LivingEntity target)
    {
        int worn = 0;
        int slots = 0;
        foreach (ItemInstance piece in target.GetArmorSlots().Items)
        {
            ++slots;
            if (!piece.IsEmpty())
                ++worn;
        }

        return slots == 0 ? 0.0f : (float)worn / slots;
    }
}

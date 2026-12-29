using System;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcTwilightForest.Gear;

internal static class Wear
{
    internal static bool IsSpent(ItemInstance stack) => GetLeft(stack) <= 0;

    internal static int GetLeft(ItemInstance stack) => stack.GetMaxDamage() - stack.AuxValue;

    internal static void Spend(ItemInstance stack, int amount, LivingEntity user)
    {
        if (user is not Player { Abilities.Instabuild: true })
            stack.AuxValue = Math.Min(stack.GetMaxDamage(), stack.AuxValue + amount);
    }
}

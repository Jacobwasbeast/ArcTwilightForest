using ArcTwilightForest.Frost;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Enchanting;

public sealed class ChillAuraEnchantment : AttackerEnchantment
{
    private const int ChillTicks = 200;

    protected override void Punish(LivingEntity attacker, int level) => Chill.Apply(attacker, ChillTicks, level - 1);
}

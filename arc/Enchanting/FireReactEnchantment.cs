using ConsolesForever.Entities;

namespace ArcTwilightForest.Enchanting;

public sealed class FireReactEnchantment : AttackerEnchantment
{
    private const int FirstSeconds = 2;
    private const int ExtraSeconds = 3;

    protected override void Punish(LivingEntity attacker, int level)
    {
        if (!attacker.IsFireImmune())
            attacker.SetSecondsOnFire(FirstSeconds + (level - 1) * ExtraSeconds);
    }
}

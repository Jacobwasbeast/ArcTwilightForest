using ConsolesForever.Entities.Effects;
using ConsolesForever.Entities.Players;

namespace ArcTwilightForest.Travellers;

internal static class VestHaste
{
    private const float Boost = 1.4f;

    internal static float FindBoost(Player player) =>
        Upgrades.Haste.IsWorking(player) && !HasStrongerEffect(player) ? Boost : 1.0f;

    private static bool HasStrongerEffect(Player player) =>
        player.HasEffect(MobEffects.ConduitPower) || player.GetEffect(MobEffects.DigSpeed) is { Amplifier: > 0 };
}

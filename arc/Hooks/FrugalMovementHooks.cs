using Arc;
using ArcTwilightForest.Travellers;
using ConsolesForever.Entities.Players;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(PlayerStatistics))]
public static class FrugalMovementHooks
{
    private const int Movements = 8;

    [WrapCall("CheckMovementStatistics", "Player::CauseFoodExhaustion", ExpectedMatches = Movements)]
    public static bool Tiring(Player player, ref float exhaustion)
    {
        exhaustion *= FrugalMovement.FindShare(player);
        return true;
    }
}

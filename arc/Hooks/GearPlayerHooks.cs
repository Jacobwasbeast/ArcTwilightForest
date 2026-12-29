using Arc;
using ArcTwilightForest.Travellers;
using ConsolesForever.Blocks.States;
using ConsolesForever.Entities.Players;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(Player))]
public static class GearPlayerHooks
{
    [Inject("MakeStuckInBlock", At.Head)]
    public static void Slowing(Player self, BlockState state, double xMultiplier, double yMultiplier,
        double zMultiplier, ref CallbackInfo ci)
    {
        if (Upgrades.Unrestrained.IsWorking(self))
            ci.Cancel();
    }

    [Inject("GetDestroySpeed", At.Return)]
    public static void Digging(Player self, BlockState state, ref CallbackInfo ci, ref float result) =>
        result *= VestHaste.FindBoost(self);

    [WrapCall("JumpFromGround", "Player::CauseFoodExhaustion")]
    public static bool Tiring(Player player, ref float exhaustion)
    {
        exhaustion *= FrugalMovement.FindShare(player);
        return true;
    }
}

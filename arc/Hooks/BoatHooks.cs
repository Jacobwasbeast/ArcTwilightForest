using Arc;
using ArcTwilightForest.Woods.Boats;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Players;
using ConsolesForever.Entities.Vehicles;
using ConsolesForever.Items;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(Boat))]
public static class BoatHooks
{
    private const float SafeFall = 3.0f;

    [Inject("GetDropItem", At.Head)]
    public static void FindItem(Boat self, ref CallbackInfo ci, ref Item result)
    {
        if (WoodBoats.Of(self) is not { } build)
            return;
        result = WoodBoats.GetItem(build);
        ci.Cancel();
    }

    [Inject("Hurt", At.Return)]
    public static void Spill(Boat self, DamageSource source, float damage, ref CallbackInfo ci, ref bool result)
    {
        if (self.Removed && !self.Level.IsClientSide && WoodBoats.HasChest(self))
            WoodBoats.SpillCargo(self);
    }

    [Inject("CheckFallDamage", At.Head)]
    public static void Smash(Boat self, double y, bool onGround, Block block, BlockPos pos, ref CallbackInfo ci)
    {
        if (!onGround || self.FallDistance <= SafeFall || self.Status != BoatStatus.OnLand || self.IsPassenger() ||
            self.Level.IsClientSide || self.Removed || WoodBoats.Of(self) is not { } build)
            return;
        WoodBoats.Smash(self, build);
        ci.Cancel();
    }

    [Inject("CanAddPassenger", At.Head)]
    public static void LimitSeats(Boat self, Entity entity, ref CallbackInfo ci, ref bool result)
    {
        if (!WoodBoats.HasChest(self))
            return;
        result = self.GetPassengers().Count == 0;
        ci.Cancel();
    }

    [Inject("PositionRider", At.Return)]
    public static void Seat(Boat self, Entity passenger, ref CallbackInfo ci)
    {
        if (self.HasPassenger(passenger) && WoodBoats.HasChest(self))
            ChestBoatUse.Seat(self, passenger);
    }

    [Inject("Interact", At.Head)]
    public static void Open(Boat self, Player player, InteractionHand hand, ref CallbackInfo ci, ref bool result)
    {
        if (player.GetItemInHand(hand).GetItem() == Items.Lead || !ChestBoatUse.OpensChest(self, player) ||
            !WoodBoats.HasChest(self))
            return;
        result = ChestBoatUse.Open(self, player);
        ci.Cancel();
    }

    [Inject("GetInteractTooltip", At.Return)]
    public static void Hint(Boat self, EntityTooltipDataHolder tooltipData, ref CallbackInfo ci, ref string result)
    {
        if (result is null or StringId.TooltipsSail && ChestBoatUse.OpensChest(self, tooltipData.Player) &&
            WoodBoats.HasChest(self))
            result = StringId.TooltipsOpen;
    }
}

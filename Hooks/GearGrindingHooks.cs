using Arc;
using ArcTwilightForest.Travellers;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(GrindstoneMenu))]
public static class GearGrindingHooks
{
    [Inject("CreateResult", At.Head)]
    public static void Grinding(GrindstoneMenu self, ref CallbackInfo ci)
    {
        if (!UpgradeRemoval.Applies(self.RepairSlots))
            return;
        self.ResultSlots.SetItem(0, UpgradeRemoval.MakeResult(self.RepairSlots));
        self.BroadcastChanges();
        ci.Cancel();
    }

    [Inject("OnTakeResult", At.Head)]
    public static void Taking(GrindstoneMenu self, Player player, ItemInstance item, ref CallbackInfo ci,
        ref ItemInstance result) => UpgradeRemoval.ReturnContents(player, self.RepairSlots);
}

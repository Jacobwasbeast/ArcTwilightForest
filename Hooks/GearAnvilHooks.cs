using Arc;
using ArcTwilightForest.Travellers;
using ConsolesForever.Items;
using ConsolesForever.Menus;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(AnvilMenu))]
public static class GearAnvilHooks
{
    [Inject("CreateResult", At.Head)]
    public static void Joining(AnvilMenu self, ref CallbackInfo ci)
    {
        if (self.InputSlots.GetItem(0).GetItem() is not TravellersItem ||
            self.InputSlots.GetItem(1).GetItem() is not TravellersItem)
            return;
        self.ResultSlots.SetItem(0, ItemInstance.Empty);
        self.RepairCost = 0;
        ci.Cancel();
    }
}

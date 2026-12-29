using Arc;
using ArcTwilightForest.Travellers.Storage;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(AbstractContainerMenu))]
public static class DisplaySlotHooks
{
    private const int SecondButton = 1;

    [Inject("Clicked", At.Head)]
    public static void Sorting(AbstractContainerMenu self, int index, int button, ClickType type, Player player,
        ref CallbackInfo ci, ref ItemInstance result)
    {
        if (type != ClickType.Pickup || button != SecondButton || index < 0 || index >= self.Slots.Count ||
            !DisplayCase.TryClick(self.Slots[index], player))
            return;
        result = ItemInstance.Empty;
        ci.Cancel();
    }
}

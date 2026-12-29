using Arc;
using ArcTwilightForest.Gear;
using ConsolesForever.Items;
using ConsolesForever.Items.Combat;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(ArmorItem))]
public static class ArcticColorHooks
{
    [Inject("GetColor", At.Return)]
    public static void Coloring(ArmorItem self, ItemInstance itemInstance, ref CallbackInfo ci, ref int result)
    {
        if (self is ArcticArmourItem && !self.HasCustomColor(itemInstance))
            result = ArcticArmourItem.UndyedColor;
    }
}

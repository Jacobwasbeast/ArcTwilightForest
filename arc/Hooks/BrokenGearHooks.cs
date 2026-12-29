using System.Collections.Generic;
using Arc;
using ArcTwilightForest.Notices;
using ArcTwilightForest.Travellers;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Attributes;
using ConsolesForever.Items;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(ItemInstance))]
public static class BrokenGearHooks
{
    [Inject("GetAttributeModifiers", At.Return)]
    public static void Losing(ItemInstance self, EquipmentSlot slot, ref CallbackInfo ci,
        ref Dictionary<AttributeId, AttributeModifier> result)
    {
        if (result.Count > 0 && self.GetItem() is TravellersItem && TravellersItem.IsBroken(self))
            result = new Dictionary<AttributeId, AttributeModifier>();
    }

    [Inject("GetHoverNameUnfiltered", At.Return)]
    public static void Naming(ItemInstance self, ref CallbackInfo ci, ref string result)
    {
        if (self.GetItem() is TravellersItem && TravellersItem.IsBroken(self))
            result += HoverLines.Fill("travellers_gear.broken");
    }
}

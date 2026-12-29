using Arc;
using ArcTwilightForest.Gear;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Items;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(Mob))]
public static class MobShieldHooks
{
    [WrapCall("DoHurtTarget", "ItemInstance::GetItem")]
    public static bool Striking(ItemInstance stack, ref Item result) =>
        KnightmetalShieldItem.TreatAsShield(stack, ref result);

    [WrapCall("GetEquipmentSlotForItem", "ItemInstance::GetItem")]
    public static bool Sorting(ItemInstance stack, ref Item result) =>
        KnightmetalShieldItem.TreatAsShield(stack, ref result);
}

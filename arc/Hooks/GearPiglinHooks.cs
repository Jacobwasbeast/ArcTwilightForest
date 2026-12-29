using Arc;
using ArcTwilightForest.Travellers;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Brain;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(PiglinAi))]
public static class GearPiglinHooks
{
    [Inject("IsWearingGold", At.Return)]
    public static void Judging(LivingEntity entity, ref CallbackInfo ci, ref bool result) =>
        result = result || entity.GetItemSlot(EquipmentSlot.Head).GetItem() == TravellersGear.Goggles ||
                 entity.GetItemSlot(EquipmentSlot.Legs).GetItem() == TravellersGear.Wings;
}

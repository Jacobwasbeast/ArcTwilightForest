using Arc;
using ArcTwilightForest.Cloth;
using ConsolesForever.Client.Renderer.Entities.Layers;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(ElytraLayer))]
public static class ShroudedWingHooks
{
    [Inject("Render", At.Head)]
    public static void Hiding(ElytraLayer self, LivingEntity entity, float limbSwing, float limbSwingAmount,
        float partialTicks, float ageInTicks, float netHeadYaw, float headPitch, float scale, bool useDisplayList,
        ref CallbackInfo ci)
    {
        if (Shroud.IsOn(entity.GetItemSlot(EquipmentSlot.Chest)))
            ci.Cancel();
    }
}

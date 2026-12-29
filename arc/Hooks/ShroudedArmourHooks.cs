using Arc;
using ArcTwilightForest.Cloth;
using ConsolesForever.Client.Renderer.Entities.Layers;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(AbstractArmorLayer))]
public static class ShroudedArmourHooks
{
    [Inject("RenderArmorPiece", At.Head)]
    public static void Hiding(AbstractArmorLayer self, LivingEntity entity, float limbSwing, float limbSwingAmount,
        float partialTicks, float ageInTicks, float netHeadYaw, float headPitch, float scale, EquipmentSlot slot,
        bool useDisplayList, ref CallbackInfo ci)
    {
        if (Shroud.IsOn(entity.GetItemSlot(slot)))
            ci.Cancel();
    }
}

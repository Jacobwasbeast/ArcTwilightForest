using Arc;
using ArcTwilightForest.Trophies;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(LivingEntityRenderer))]
public static class TrophyHeadHooks
{
    [Inject("RenderModel", At.Head)]
    public static void HideHead(LivingEntityRenderer self, LivingEntity entity, float limbSwing,
        float limbSwingAmount, float ageInTicks, float netHeadYaw, float headPitch, float scale,
        ref CallbackInfo ci) => SetHidden(self, entity, true);

    [Inject("RenderModel", At.Return)]
    public static void ShowHead(LivingEntityRenderer self, LivingEntity entity, float limbSwing,
        float limbSwingAmount, float ageInTicks, float netHeadYaw, float headPitch, float scale,
        ref CallbackInfo ci) => SetHidden(self, entity, false);

    private static void SetHidden(LivingEntityRenderer renderer, LivingEntity entity, bool isHidden)
    {
        if (entity.GetItemSlot(EquipmentSlot.Head).GetItem() is not TrophyItem ||
            renderer.GetModel() is not HumanoidModel model)
            return;
        model.Head.Hidden = isHidden;
        model.Hat.Hidden = isHidden;
    }
}

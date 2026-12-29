using ArcTwilightForest.Rendering.Shapes;
using ConsolesForever.Client.Models;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Packs;

namespace ArcTwilightForest.Rendering.Mobs;

internal sealed class SkeletonDruidModel : ShapeHumanoidModel
{
    internal SkeletonDruidModel() : base("skeleton_druid")
    {
    }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        base.SetupAnim(limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale, entity, skinAdjustments);
        if (entity is Mob mob && mob.IsAggressive())
            RaiseArms(ageInTicks);
    }

    public override void TranslateToHandItem(float scale, HumanoidArm arm)
    {
        ModelPart part = GetArm(arm);
        float grip = arm == HumanoidArm.Right ? 1.0f : -1.0f;
        part.X += grip;
        part.TranslateTo(scale);
        part.X -= grip;
    }
}

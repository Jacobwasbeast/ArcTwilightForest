using ArcTwilightForest.Rendering.Shapes;
using ConsolesForever.Entities;
using ConsolesForever.Packs;

namespace ArcTwilightForest.Rendering.Mobs;

internal sealed class WraithModel : ShapeHumanoidModel
{
    internal WraithModel() : base("wraith")
    {
        RightLeg.Show = false;
        LeftLeg.Show = false;
    }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        base.SetupAnim(limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale, entity, skinAdjustments);
        RaiseArms(ageInTicks);
    }
}

using ArcTwilightForest.Rendering.Shapes;
using ConsolesForever.Entities;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Mobs;

internal sealed class TrollModel : ShapeHumanoidModel
{
    internal TrollModel() : base("troll")
    {
    }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        TurnHead(netHeadYaw, headPitch);
        SwingLegs(limbSwing, limbSwingAmount);
        if (entity.GetPassengers().Count > 0)
        {
            PoseArm(RightArm, Mth.PI);
            PoseArm(LeftArm, Mth.PI);
        }
        else
            SwingArms(limbSwing, limbSwingAmount, ageInTicks);

        if (AttackTime <= 0.0f)
            return;
        float swing = Mth.PI * (1.0f - AttackTime);
        RightArm.XRot -= swing;
        LeftArm.XRot -= swing;
    }
}

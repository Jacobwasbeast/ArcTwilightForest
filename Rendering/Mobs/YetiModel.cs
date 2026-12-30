using ArcTwilightForest.Mobs.Monsters;
using ArcTwilightForest.Rendering.Shapes;
using ConsolesForever.Client.Models;
using ConsolesForever.Entities;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Mobs;

internal sealed class YetiModel : ShapeHumanoidModel
{
    private readonly ModelPart _rightEye;
    private readonly ModelPart _leftEye;
    private readonly ModelPart _angryRightEye;
    private readonly ModelPart _angryLeftEye;

    internal YetiModel() : base("yeti")
    {
        _rightEye = Child(Body, "right_eye");
        _leftEye = Child(Body, "left_eye");
        _angryRightEye = Child(Body, "angry_right_eye");
        _angryLeftEye = Child(Body, "angry_left_eye");
    }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        bool isAngry = ((Yeti)entity).IsAngry;
        bool isHolding = entity.GetPassengers().Count > 0;
        ShowEyes(isAngry);
        TurnHead(netHeadYaw, headPitch);
        SwingLegs(limbSwing, limbSwingAmount);
        if (isAngry)
            RaiseArms(ageInTicks);
        else
            SwingArms(limbSwing, limbSwingAmount, ageInTicks);
        if (!isHolding)
            return;
        float lift = isAngry ? -Mth.PI / 2.0f : Mth.PI;
        RightArm.XRot += lift;
        LeftArm.XRot += lift;
    }

    private void ShowEyes(bool isAngry)
    {
        _rightEye.Show = !isAngry;
        _leftEye.Show = !isAngry;
        _angryRightEye.Show = isAngry;
        _angryLeftEye.Show = isAngry;
    }
}

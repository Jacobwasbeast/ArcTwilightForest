using System;
using ArcTwilightForest.Mobs.Monsters.Tower;
using ArcTwilightForest.Rendering.Shapes;
using ConsolesForever.Client.Models;
using ConsolesForever.Entities;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Mobs.Tower;

internal sealed class CarminiteGolemModel : ShapeModel
{
    private const float Period = 13.0f;
    private const float PunchPeriod = 10.0f;
    private const float Swinging = 1.5f;
    private const float Rest = -0.2f;
    private const float Raised = -2.0f;

    private readonly ModelPart _head;
    private readonly ModelPart _rightArm;
    private readonly ModelPart _leftArm;
    private readonly ModelPart _rightLeg;
    private readonly ModelPart _leftLeg;

    internal CarminiteGolemModel() : base("carminite_golem", null)
    {
        _head = Part("head");
        _rightArm = Part("right_arm");
        _leftArm = Part("left_arm");
        _rightLeg = Part("right_leg");
        _leftLeg = Part("left_leg");
    }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        _head.YRot = netHeadYaw * Mth.DegToRad;
        _head.XRot = headPitch * Mth.DegToRad;
        float step = Swinging * Wave(limbSwing, Period);
        _leftLeg.XRot = -step * limbSwingAmount;
        _rightLeg.XRot = step * limbSwingAmount;
        float sway = MathF.Cos(ageInTicks * 0.09f) * 0.05f + 0.05f;
        _rightArm.ZRot = sway;
        _leftArm.ZRot = -sway;
    }

    public override void PrepareMobModel(LivingEntity entity, float limbSwing, float limbSwingAmount,
        float partialTicks)
    {
        float punch = ((CarminiteGolem)entity).GetSwing(partialTicks);
        float step = Swinging * Wave(limbSwing, Period);
        float raised = Raised + Swinging * Wave(punch, PunchPeriod);
        _rightArm.XRot = punch > 0.0f ? raised : (Rest + step) * limbSwingAmount;
        _leftArm.XRot = punch > 0.0f ? raised : (Rest - step) * limbSwingAmount;
    }

    internal static float Wave(float time, float period) =>
        (Math.Abs(time % period - period * 0.5f) - period * 0.25f) / (period * 0.25f);
}

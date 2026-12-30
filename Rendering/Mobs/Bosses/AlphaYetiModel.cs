using ArcTwilightForest.Mobs.Bosses.YetiLair;
using ArcTwilightForest.Rendering.Shapes;
using ConsolesForever.Entities;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Mobs.Bosses;

internal sealed class AlphaYetiModel : ShapeHumanoidModel
{
    private const float SlumpedBody = 6.0f;
    private const float SlumpedLegs = 12.0f;
    private const float RampageStride = 0.66f;

    private readonly float _bodyHeight;
    private readonly float _legHeight;

    internal AlphaYetiModel() : base("alpha_yeti")
    {
        _bodyHeight = Body.Y;
        _legHeight = RightLeg.Y;
    }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        var yeti = (AlphaYeti)entity;
        TurnHead(netHeadYaw, headPitch);
        Body.XRot = headPitch * Mth.DegToRad;
        SwingLegs(limbSwing, limbSwingAmount);
        RightLeg.YRot = 0.0f;
        LeftLeg.YRot = 0.0f;
        RaiseArms(ageInTicks);
        SetHeight(yeti.IsTired ? SlumpedBody : _bodyHeight, yeti.IsTired ? SlumpedLegs : _legHeight);
        if (yeti.IsTired)
            Slump(limbSwing, limbSwingAmount);
        if (yeti.IsRampaging)
            Flail(limbSwing, limbSwingAmount);
        if (yeti.GetPassengers().Count == 0)
            return;
        RightArm.XRot += Mth.PI;
        LeftArm.XRot += Mth.PI;
    }

    private void SetHeight(float body, float legs)
    {
        Body.Y = body;
        RightLeg.Y = legs;
        LeftLeg.Y = legs;
    }

    private void Slump(float limbSwing, float limbSwingAmount)
    {
        RightArm.XRot = Mth.Cos(limbSwing * Stride + Mth.PI) * limbSwingAmount - Mth.PI / 5.0f;
        LeftArm.XRot = Mth.Cos(limbSwing * Stride) * limbSwingAmount - Mth.PI / 5.0f;
        RightArm.ZRot = 0.0f;
        LeftArm.ZRot = 0.0f;
        RightLeg.XRot = -Mth.PI * 2.0f / 5.0f;
        LeftLeg.XRot = RightLeg.XRot;
        RightLeg.YRot = Mth.PI / 10.0f;
        LeftLeg.YRot = -RightLeg.YRot;
    }

    private void Flail(float limbSwing, float limbSwingAmount)
    {
        RightArm.XRot = Mth.Cos(limbSwing * RampageStride + Mth.PI) * limbSwingAmount + Mth.PI * 1.25f;
        LeftArm.XRot = Mth.Cos(limbSwing * RampageStride) * limbSwingAmount + Mth.PI * 1.25f;
        float spread = Mth.Cos(limbSwing * 0.25f) * 0.5f + 0.5f;
        RightArm.YRot += spread;
        LeftArm.YRot -= spread;
        RightArm.ZRot = 0.0f;
        LeftArm.ZRot = 0.0f;
    }
}

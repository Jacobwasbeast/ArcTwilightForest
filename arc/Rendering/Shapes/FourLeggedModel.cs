using ConsolesForever.Client.Models;
using ConsolesForever.Entities;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Shapes;

internal class FourLeggedModel : ShapeModel
{
    private readonly ModelPart _rightHindLeg;
    private readonly ModelPart _leftHindLeg;
    private readonly ModelPart _rightFrontLeg;
    private readonly ModelPart _leftFrontLeg;

    internal FourLeggedModel(string shape, YoungPose? youngPose) : base(shape, youngPose)
    {
        Head = Part("head");
        _rightHindLeg = Part("right_hind_leg");
        _leftHindLeg = Part("left_hind_leg");
        _rightFrontLeg = Part("right_front_leg");
        _leftFrontLeg = Part("left_front_leg");
    }

    protected ModelPart Head { get; }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        Head.XRot = headPitch * Mth.DegToRad;
        Head.YRot = netHeadYaw * Mth.DegToRad;
        float step = Mth.Cos(limbSwing * Stride) * Swing * limbSwingAmount;
        float counterStep = Mth.Cos(limbSwing * Stride + Mth.PI) * Swing * limbSwingAmount;
        _rightHindLeg.XRot = step;
        _leftHindLeg.XRot = counterStep;
        _rightFrontLeg.XRot = counterStep;
        _leftFrontLeg.XRot = step;
    }
}

using ArcTwilightForest.Rendering.Shapes;
using ConsolesForever.Client.Models;
using ConsolesForever.Entities;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Mobs;

internal sealed class PenguinModel : ShapeModel
{
    private const float Waddle = 0.7f;

    private readonly ModelPart _head;
    private readonly ModelPart _rightWing;
    private readonly ModelPart _leftWing;
    private readonly ModelPart _rightLeg;
    private readonly ModelPart _leftLeg;

    internal PenguinModel() : base("penguin", null)
    {
        _head = Part("head");
        _rightWing = Part("right_arm");
        _leftWing = Part("left_arm");
        _rightLeg = Part("right_leg");
        _leftLeg = Part("left_leg");
    }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        _head.XRot = headPitch * Mth.DegToRad;
        _head.YRot = netHeadYaw * Mth.DegToRad;
        _rightLeg.XRot = Mth.Cos(limbSwing) * Waddle * limbSwingAmount;
        _leftLeg.XRot = Mth.Cos(limbSwing + Mth.PI) * Waddle * limbSwingAmount;
        _rightWing.ZRot = ageInTicks;
        _leftWing.ZRot = -ageInTicks;
    }
}

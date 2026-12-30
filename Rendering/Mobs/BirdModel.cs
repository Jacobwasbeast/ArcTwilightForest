using ArcTwilightForest.Mobs.Animals;
using ArcTwilightForest.Rendering.Shapes;
using ConsolesForever.Client.Models;
using ConsolesForever.Entities;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Mobs;

internal sealed class BirdModel : ShapeModel
{
    private const float HeadTilt = -0.2617994f;
    private const float TiltingTurn = 5.0f;

    private readonly ModelPart _head;
    private readonly ModelPart _rightWing;
    private readonly ModelPart _leftWing;
    private readonly ModelPart _rightLeg;
    private readonly ModelPart _leftLeg;
    private readonly float _legHeight;
    private readonly float _flyingLift;
    private readonly bool _tiltsHead;

    internal BirdModel(string shape, string legs, float flyingLift, bool tiltsHead) : base(shape, null)
    {
        ModelPart body = Part("body");
        _head = Part("head");
        _rightWing = Child(body, "right_wing");
        _leftWing = Child(body, "left_wing");
        _rightLeg = Part("right_" + legs);
        _leftLeg = Part("left_" + legs);
        _legHeight = _rightLeg.Y;
        _flyingLift = flyingLift;
        _tiltsHead = tiltsHead;
    }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        _head.XRot = headPitch * Mth.DegToRad;
        _head.YRot = netHeadYaw * Mth.DegToRad;
        _head.ZRot = _tiltsHead && netHeadYaw > TiltingTurn ? HeadTilt : 0.0f;
        _rightLeg.XRot = Mth.Cos(limbSwing * Stride) * Swing * limbSwingAmount;
        _leftLeg.XRot = Mth.Cos(limbSwing * Stride + Mth.PI) * Swing * limbSwingAmount;
        _rightWing.ZRot = ageInTicks;
        _leftWing.ZRot = -ageInTicks;
        float height = ((ForestBird)entity).IsLanded ? _legHeight : _legHeight - _flyingLift;
        _rightLeg.Y = height;
        _leftLeg.Y = height;
    }
}

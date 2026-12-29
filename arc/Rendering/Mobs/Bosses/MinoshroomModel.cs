using ArcTwilightForest.Mobs.Bosses.Labyrinth;
using ArcTwilightForest.Rendering.Shapes;
using ConsolesForever.Client.Models;
using ConsolesForever.Entities;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Mobs.Bosses;

internal sealed class MinoshroomModel : ShapeHumanoidModel
{
    private const float HalfTurn = Mth.PI / 2.0f;
    private const float RaisedAxe = -1.8f;
    private const float AxeTilt = -0.2f;

    private readonly ModelPart _leftFrontLeg;
    private readonly ModelPart _rightFrontLeg;
    private readonly ModelPart _leftBackLeg;
    private readonly ModelPart _rightBackLeg;

    internal MinoshroomModel() : base("minoshroom")
    {
        Torso = Part("cow_torso");
        _leftFrontLeg = Part("left_front_leg");
        _rightFrontLeg = Part("right_front_leg");
        _leftBackLeg = Part("left_back_leg");
        _rightBackLeg = Part("right_back_leg");
        RightLeg.Show = false;
        LeftLeg.Show = false;
    }

    internal ModelPart Torso { get; }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        base.SetupAnim(limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale, entity, skinAdjustments);
        float step = Mth.Cos(limbSwing * Stride) * Swing * limbSwingAmount;
        _leftFrontLeg.XRot = step;
        _rightFrontLeg.XRot = -step;
        _leftBackLeg.XRot = -step;
        _rightBackLeg.XRot = step;
        float rear = ((Minoshroom)entity).GetRear(ageInTicks - entity.TickCount);
        rear *= rear;
        Lift(rear);
        if (rear <= 0.0f)
            return;
        PoseArm(RightArm, rear * RaisedAxe);
        RightArm.ZRot = AxeTilt;
        PoseArm(LeftArm, 0.0f);
        _leftFrontLeg.XRot -= rear * Mth.PI * 0.3f;
        _rightFrontLeg.XRot -= rear * Mth.PI * 0.3f;
    }

    private void Lift(float rear)
    {
        Place(_leftFrontLeg, 12.0f - 5.0f * rear, rear - 4.0f);
        Place(_rightFrontLeg, _leftFrontLeg.Y, _leftFrontLeg.Z);
        Place(Torso, 5.0f + rear, 2.0f + 4.0f * rear);
        Torso.XRot = HalfTurn - rear * Mth.PI * 0.2f;
        float back = 6.0f * rear - 9.0f;
        Place(Head, -6.0f - 3.0f * rear, back);
        Place(Body, Head.Y, back);
        Place(RightArm, -4.0f - 3.0f * rear, back);
        Place(LeftArm, RightArm.Y, back);
    }

    private static void Place(ModelPart part, float y, float z)
    {
        part.Y = y;
        part.Z = z;
    }
}

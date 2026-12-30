using ArcTwilightForest.Rendering.Shapes;
using ConsolesForever.Client.Models;
using ConsolesForever.Entities;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Mobs.Bosses;

internal sealed class HydraModel : ShapeModel
{
    private static readonly string[] s_separate = { "head_1", "head_2", "head_3", "neck_1a", "neck_2a", "neck_3a" };

    private readonly ModelPart _rightLeg;
    private readonly ModelPart _leftLeg;

    internal HydraModel() : base("hydra", null)
    {
        _rightLeg = Part("right_leg");
        _leftLeg = Part("left_leg");
        foreach (string part in s_separate)
            Part(part).Show = false;
    }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        _rightLeg.XRot = Mth.Cos(limbSwing * Stride) * Swing * limbSwingAmount;
        _leftLeg.XRot = -_rightLeg.XRot;
    }
}

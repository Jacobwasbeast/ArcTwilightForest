using ArcTwilightForest.Rendering.Shapes;
using ConsolesForever.Client.Models;
using ConsolesForever.Entities;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Mobs;

internal sealed class SquirrelModel : FourLeggedModel
{
    private const float RunningSpeed = 0.2f;
    private const float MostWiggle = 0.6f;

    private readonly ModelPart _tail;
    private readonly ModelPart _middle;
    private readonly ModelPart _tip;

    internal SquirrelModel() : base("squirrel", new YoungPose(false, 4.0f, 4.0f))
    {
        _tail = Child(Part("body"), "tail");
        _middle = Child(_tail, "tail_1");
        _tip = Child(_middle, "tail_2");
    }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        base.SetupAnim(limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale, entity,
            skinAdjustments);
        if (limbSwingAmount > RunningSpeed)
        {
            float wiggle = Mth.StdMin(limbSwingAmount, MostWiggle);
            _tail.XRot = 0.2f + (Mth.Cos(ageInTicks * 0.6662f) - Mth.PI / 3.0f) * wiggle;
            _middle.XRot = Mth.Cos(ageInTicks * 0.7774f) * 1.2f * wiggle;
            _tip.XRot = Mth.Cos(ageInTicks * 0.8886f + Mth.PI / 2.0f) * 1.4f * wiggle;
        }
        else
        {
            _tail.XRot = 0.2f + Mth.Cos(ageInTicks * 0.3335f) * 0.15f;
            _middle.XRot = 0.1f + Mth.Cos(ageInTicks * 0.4445f) * 0.2f;
            _tip.XRot = 0.1f + Mth.Cos(ageInTicks * 0.5555f) * 0.25f;
        }
    }
}

using ConsolesForever.Client.Models;
using ConsolesForever.Entities;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Mobs;

internal sealed class PinchBeetleModel : BeetleModel
{
    private const float Closed = Mth.PI / 4.0f;
    private const float Open = Mth.PI / 9.0f;

    private readonly ModelPart _rightPincer;
    private readonly ModelPart _leftPincer;

    internal PinchBeetleModel() : base("pinch_beetle", false)
    {
        _rightPincer = Child(Head, "right_pincher");
        _leftPincer = Child(Head, "left_pincher");
    }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        base.SetupAnim(limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale, entity, skinAdjustments);
        bool isHolding = entity.GetPassengers().Count > 0;
        _rightPincer.YRot = isHolding ? Open - Mth.PI - Mth.PI / 18.0f : Mth.PI - Closed;
        _leftPincer.YRot = isHolding ? Open : Closed;
    }
}

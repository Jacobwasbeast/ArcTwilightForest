using ConsolesForever.Client.Models;
using ConsolesForever.Entities;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Mobs;

internal sealed class SlimeBeetleModel : BeetleModel
{
    private readonly ModelPart _tailBottom;
    private readonly ModelPart _tailTop;
    private readonly ModelPart _slimeCenter;
    private readonly ModelPart _slime;

    internal SlimeBeetleModel() : base("slime_beetle", true)
    {
        _tailBottom = Part("tail_bottom");
        _tailTop = Child(_tailBottom, "tail_top");
        _slimeCenter = Child(_tailTop, "slime_center");
        _slime = Child(_slimeCenter, "slime");
        _slime.Show = false;
    }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        base.SetupAnim(limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale, entity, skinAdjustments);
        _tailBottom.XRot = Mth.Cos(ageInTicks * 0.3335f) * 0.15f;
        _tailTop.XRot = Mth.Cos(ageInTicks * 0.4445f) * 0.2f;
        _slimeCenter.XRot = Mth.Cos(ageInTicks * 0.5555f + 0.25f) * 0.25f;
    }

    internal void DrawSlime(float scale)
    {
        _slime.Show = true;
        _tailBottom.Render(scale, false, false);
        _slime.Show = false;
    }
}

using ArcTwilightForest.Rendering.Shapes;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Mobs;

internal sealed class KoboldModel : ShapeHumanoidModel
{
    private const float Paws = -Mth.PI * 0.15f;
    private const float ClosedJaw = 0.20944f;
    private const float OpenJaw = 1.44f;
    private const float ItemLift = -0.075f;
    private const float ItemSize = 0.75f;

    private readonly ModelPart _jaw;

    internal KoboldModel() : base("kobold") => _jaw = Child(Head, "mouth");

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        TurnHead(netHeadYaw, headPitch);
        SwingLegs(limbSwing, limbSwingAmount);
        float spread = Mth.Cos(ageInTicks * 0.19f) * 0.15f + 0.05f;
        float lift = Mth.Sin(ageInTicks * 0.267f) * 0.25f;
        RightArm.XRot = Paws + lift;
        LeftArm.XRot = Paws - lift;
        RightArm.ZRot = spread;
        LeftArm.ZRot = -spread;
        _jaw.XRot = entity.Yd > 0.0 ? OpenJaw : ClosedJaw;
    }

    public override void TranslateToHandItem(float scale, HumanoidArm arm)
    {
        base.TranslateToHandItem(scale, arm);
        GlStateManager.Translatef(0.0f, ItemLift, 0.0f);
        GlStateManager.Scalef(ItemSize, ItemSize, ItemSize);
    }
}

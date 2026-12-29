using ArcTwilightForest.Mobs.Bosses.Stronghold;
using ArcTwilightForest.Rendering.Shapes;
using ConsolesForever.Entities;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Mobs.Bosses;

internal sealed class KnightPhantomModel : ShapeHumanoidModel
{
    private const float LegSpeed = 0.3f;
    private const float LegSwing = 0.2f;
    private const float LegLift = 0.4f;

    internal KnightPhantomModel() : base("knight_phantom")
    {
    }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        base.SetupAnim(limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale, entity, skinAdjustments);
        float lift = LegSwing * Mth.Sin(ageInTicks * LegSpeed) + LegLift;
        PoseArm(RightLeg, lift);
        PoseArm(LeftLeg, lift);
    }

    public override void Render(Entity entity, float limbSwing, float limbSwingAmount, float ageInTicks,
        float netHeadYaw, float headPitch, float scale, bool useDisplayList)
    {
        if (((KnightPhantom)entity).IsCharging)
            base.Render(entity, limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale, useDisplayList);
    }
}

using ArcTwilightForest.Mobs.Bosses.AuroraPalace;
using ArcTwilightForest.Rendering.Shapes;
using ConsolesForever.Entities;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Mobs.Bosses;

internal sealed class SnowQueenModel : ShapeHumanoidModel
{
    private const float HalfTurn = Mth.PI;
    private const float QuarterTurn = Mth.PI / 2.0f;

    internal SnowQueenModel() : base("snow_queen")
    {
    }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        base.SetupAnim(limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale, entity, skinAdjustments);
        var queen = (SnowQueen)entity;
        if (queen.Phase != QueenPhase.Beam)
            return;
        if (queen.IsBreathing)
        {
            RaiseArms(ageInTicks);
            return;
        }

        RightArm.XRot += HalfTurn;
        LeftArm.XRot += HalfTurn;
    }
}

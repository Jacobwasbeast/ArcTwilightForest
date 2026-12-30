using ConsolesForever.Client.Models;
using ConsolesForever.Core;
using ConsolesForever.Entities.Decoration;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Armour;

internal static class StandPose
{
    private const float LegSide = 1.9f;
    private const float LegHeight = 12.0f;

    internal static void Apply(HumanoidModel model, ArmorStand stand)
    {
        Turn(model.Head, stand.GetHeadPose());
        model.Head.SetPos(0.0f, 1.0f, 0.0f);
        Turn(model.Body, stand.GetBodyPose());
        Turn(model.LeftArm, stand.GetLeftArmPose());
        Turn(model.RightArm, stand.GetRightArmPose());
        Turn(model.LeftLeg, stand.GetLeftLegPose());
        model.LeftLeg.SetPos(LegSide, LegHeight, 0.0f);
        Turn(model.RightLeg, stand.GetRightLegPose());
        model.RightLeg.SetPos(-LegSide, LegHeight, 0.0f);
        Model.CopyModelPart(model.Head, model.Hat);
    }

    private static void Turn(ModelPart part, Vec3 pose)
    {
        part.XRot = (float)pose.X * Mth.DegToRad;
        part.YRot = (float)pose.Y * Mth.DegToRad;
        part.ZRot = (float)pose.Z * Mth.DegToRad;
    }
}

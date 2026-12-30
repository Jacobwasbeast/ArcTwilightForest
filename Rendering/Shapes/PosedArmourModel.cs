using ConsolesForever.Client.Models;
using ConsolesForever.Entities;
using ConsolesForever.Packs;

namespace ArcTwilightForest.Rendering.Shapes;

internal sealed class PosedArmourModel : HumanoidModel
{
    private readonly HumanoidModel _wearer;

    internal PosedArmourModel(HumanoidModel wearer, float inflate) : base(new ModelDefinition(), inflate, true) =>
        _wearer = wearer;

    internal static void CopyPose(ModelPart from, ModelPart to)
    {
        to.X = from.X;
        to.Y = from.Y;
        to.OriginalY = from.OriginalY;
        to.Z = from.Z;
        to.XRot = from.XRot;
        to.YRot = from.YRot;
        to.ZRot = from.ZRot;
    }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        CopyPose(_wearer.Head, Head);
        CopyPose(_wearer.Hat, Hat);
        CopyPose(_wearer.Body, Body);
        CopyPose(_wearer.RightArm, RightArm);
        CopyPose(_wearer.LeftArm, LeftArm);
        CopyPose(_wearer.RightLeg, RightLeg);
        CopyPose(_wearer.LeftLeg, LeftLeg);
    }
}

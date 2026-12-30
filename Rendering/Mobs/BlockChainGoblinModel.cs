using ArcTwilightForest.Rendering.Shapes;
using ConsolesForever.Entities;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Mobs;

internal sealed class BlockChainGoblinModel : ShapeHumanoidModel
{
    internal BlockChainGoblinModel() : base("blockchain_goblin")
    {
    }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        base.SetupAnim(limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale, entity, skinAdjustments);
        RightArm.XRot += Mth.PI;
        LeftArm.XRot += Mth.PI;
    }
}

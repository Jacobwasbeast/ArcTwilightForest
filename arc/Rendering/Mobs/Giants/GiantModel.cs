using ConsolesForever.Client.Models.Players;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Mobs.Giants;

internal sealed class GiantModel : PlayerModel
{
    internal GiantModel(bool slimArms, bool isTall) : base(0.0f, slimArms, isTall)
    {
    }

    public override void Render(Entity entity, float limbSwing, float limbSwingAmount, float ageInTicks,
        float netHeadYaw, float headPitch, float scale, bool useDisplayList)
    {
        SkinAdjustments = GiantRenderer.Player.GetSkinAdjustments();
        SetupAnim(limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale, entity, SkinAdjustments);
        Render(this, scale, useDisplayList);
    }
}

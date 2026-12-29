using ArcTwilightForest.Rendering.Shapes;
using ConsolesForever.Client.Models;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs.Animals;
using ConsolesForever.Packs;

namespace ArcTwilightForest.Rendering.Mobs;

internal sealed class BighornModel : FourLeggedModel
{
    private const float HeadHeight = 6.0f;
    private const float GrazingDrop = 9.0f;

    private readonly ModelPart _leftHorn;
    private readonly ModelPart _rightHorn;
    private float _grazingTurn;

    internal BighornModel() : base("bighorn_sheep", new YoungPose(false, 8.0f, 4.0f))
    {
        _leftHorn = Child(Head, "left_horn");
        _rightHorn = Child(Head, "right_horn");
    }

    public override void PrepareMobModel(LivingEntity entity, float limbSwing, float limbSwingAmount,
        float partialTicks)
    {
        var sheep = (Sheep)entity;
        _leftHorn.Show = !sheep.IsBaby();
        _rightHorn.Show = !sheep.IsBaby();
        Head.Y = HeadHeight + GrazingDrop * sheep.GetHeadEatPositionScale(partialTicks);
        _grazingTurn = sheep.GetHeadEatAngleScale(partialTicks);
    }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        base.SetupAnim(limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale, entity,
            skinAdjustments);
        Head.XRot = _grazingTurn;
    }
}

using ArcTwilightForest.Rendering.Shapes;
using ConsolesForever.Client.Models;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Mobs;

internal sealed class DeerModel : FourLeggedModel
{
    private readonly ModelPart _leftAntler;
    private readonly ModelPart _rightAntler;

    internal DeerModel() : base("deer", new YoungPose(true, 15.25f, 4.0f))
    {
        _leftAntler = Child(Head, "left_antler");
        _rightAntler = Child(Head, "right_antler");
    }

    public override void PrepareMobModel(LivingEntity entity, float limbSwing, float limbSwingAmount,
        float partialTicks)
    {
        _leftAntler.Show = !entity.IsBaby();
        _rightAntler.Show = !entity.IsBaby();
    }
}

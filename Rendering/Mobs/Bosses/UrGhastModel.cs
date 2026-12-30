using ArcTwilightForest.Rendering.Shapes;
using ConsolesForever.Client.Models;
using ConsolesForever.Entities;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Mobs.Bosses;

internal sealed class UrGhastModel : ShapeModel
{
    private readonly ModelPart _body;
    private readonly GhastTentacles _tentacles;

    internal UrGhastModel() : base("ur_ghast", null)
    {
        _body = Part("body");
        _tentacles = new GhastTentacles(_body);
    }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        _body.YRot = netHeadYaw * Mth.DegToRad;
        _body.XRot = headPitch * Mth.DegToRad;
        _tentacles.Wave(ageInTicks);
    }
}

using System;
using ArcTwilightForest.Rendering.Shapes;
using ConsolesForever.Client.Models;
using ConsolesForever.Entities;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Mobs.Tower;

internal sealed class CarminiteGhastModel : ShapeModel
{
    private const int TentacleCount = 9;

    private readonly ModelPart _body;
    private readonly ModelPart[] _tentacles = new ModelPart[TentacleCount];

    internal CarminiteGhastModel() : base("carminite_ghast", null)
    {
        _body = Part("body");
        for (int i = 0; i < TentacleCount; ++i)
            _tentacles[i] = Child(_body, "tentacle_" + i);
    }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        _body.YRot = netHeadYaw * Mth.DegToRad;
        _body.XRot = headPitch * Mth.DegToRad;
        for (int i = 0; i < TentacleCount; ++i)
            _tentacles[i].XRot = 0.2f * MathF.Sin(ageInTicks * 0.3f + i) + 0.4f;
    }
}

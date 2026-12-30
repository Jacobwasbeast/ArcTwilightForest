using System;
using ArcTwilightForest.Rendering.Shapes;
using ConsolesForever.Client.Models;
using ConsolesForever.Entities;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Mobs.Castle;

internal sealed class AdherentModel : ShapeModel
{
    private readonly ModelPart _head;
    private readonly ModelPart _rightArm;
    private readonly ModelPart _leftArm;

    internal AdherentModel() : base("adherent", null)
    {
        _head = Part("head");
        _rightArm = Part("right_arm");
        _leftArm = Part("left_arm");
    }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        _head.YRot = netHeadYaw * Mth.DegToRad;
        _head.XRot = headPitch * Mth.DegToRad;
        float spread = MathF.Cos((ageInTicks + 10.0f) * 0.133f) * 0.3f + 0.3f;
        float swing = MathF.Sin(ageInTicks * 0.067f) * 0.05f;
        _rightArm.ZRot = spread;
        _leftArm.ZRot = -spread;
        _rightArm.XRot = swing;
        _leftArm.XRot = -swing;
    }
}

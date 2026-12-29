using System;
using ArcTwilightForest.Rendering.Shapes;
using ConsolesForever.Client.Models;
using ConsolesForever.Entities;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Mobs;

internal class BeetleModel : ShapeModel
{
    private const int Pairs = 3;
    private const float Lean = Mth.PI / 11.0f;
    private const float MiddleLean = Lean * 0.74f;
    private const float Fan = Mth.PI / 8.0f;
    private const float Step = 0.4f;

    private readonly ModelPart _head;
    private readonly ModelPart[] _leftLegs = new ModelPart[Pairs];
    private readonly ModelPart[] _rightLegs = new ModelPart[Pairs];
    private readonly float _frontFan;

    internal BeetleModel(string shape, bool hasFrontLegsFirst) : base(shape, null)
    {
        _head = Part("head");
        _frontFan = hasFrontLegsFirst ? Fan * 2.0f : -Fan * 2.0f;
        for (int i = 0; i < Pairs; ++i)
        {
            _leftLegs[i] = Part("left_leg_" + (i + 1));
            _rightLegs[i] = Part("right_leg_" + (i + 1));
        }
    }

    protected ModelPart Head => _head;

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        _head.YRot = netHeadYaw * Mth.DegToRad;
        _head.XRot = headPitch * Mth.DegToRad;
        MoveLegs(0, Lean, _frontFan, limbSwing * Stride, 0.0f, limbSwingAmount);
        MoveLegs(1, MiddleLean, Fan, limbSwing * Stride, Mth.PI, limbSwingAmount);
        MoveLegs(2, Lean, -_frontFan, limbSwing * Stride, Mth.PI * 1.5f, limbSwingAmount);
    }

    private void MoveLegs(int pair, float lean, float fan, float swing, float phase, float amount)
    {
        float turn = fan - Mth.Cos(swing * 2.0f + phase) * Step * amount;
        float lift = lean + Math.Abs(Mth.Sin(swing + phase) * Step) * amount;
        _leftLegs[pair].YRot = turn;
        _rightLegs[pair].YRot = -turn;
        _leftLegs[pair].ZRot = lift;
        _rightLegs[pair].ZRot = -lift;
    }
}

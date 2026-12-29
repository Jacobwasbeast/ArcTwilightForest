using System;
using ArcTwilightForest.Mobs.Monsters;
using ArcTwilightForest.Rendering.Shapes;
using ConsolesForever.Client.Models;
using ConsolesForever.Entities;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Mobs;

internal sealed class HelmetCrabModel : ShapeModel
{
    private const int Pairs = 2;
    private const float Lean = Mth.PI / 4.0f;
    private const float LegLean = Lean * 0.74f;
    private const float Fan = Mth.PI / 8.0f;
    private const float Step = 0.4f;
    private const float ClawTurn = -1.319531f;
    private const float HelmetTilt = 25.0f;
    private const float QuarterTurn = 90.0f;
    private const float RollTicks = 12.5f;

    private readonly ModelPart _crab;
    private readonly ModelPart _body;
    private readonly ModelPart _helmet;
    private readonly ModelPart _rightClaw;
    private readonly ModelPart _leftClaw;
    private readonly ModelPart[] _rightLegs = new ModelPart[Pairs];
    private readonly ModelPart[] _leftLegs = new ModelPart[Pairs];

    internal HelmetCrabModel() : base("helmet_crab", null)
    {
        _crab = Part("crab");
        _helmet = Part("helmet_base");
        _body = Child(_crab, "body");
        _rightClaw = Child(_crab, "right_claw");
        _leftClaw = Child(_crab, "left_claw");
        for (int i = 0; i < Pairs; ++i)
        {
            _rightLegs[i] = Child(_crab, "right_leg_" + (i + 1));
            _leftLegs[i] = Child(_crab, "left_leg_" + (i + 1));
        }
    }

    public override void PrepareMobModel(LivingEntity entity, float limbSwing, float limbSwingAmount,
        float partialTicks)
    {
        var crab = (HelmetCrab)entity;
        float yaw = crab.GetHelmetYaw(partialTicks) -
                    (crab.YBodyRotO + Mth.WrapDegrees(crab.YBodyRot - crab.YBodyRotO) * partialTicks);
        _helmet.YRot = (Mth.WrapDegrees(yaw) - HelmetTilt) * Mth.DegToRad;
        _crab.ZRot = GetRoll(crab, partialTicks);
    }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        _crab.YRot = netHeadYaw * Mth.DegToRad;
        _body.XRot = headPitch * Mth.DegToRad;
        float swing = limbSwing * Stride;
        MoveLegs(0, Fan, swing, Mth.PI, limbSwingAmount);
        MoveLegs(1, -Fan, swing, Mth.PI / 2.0f, limbSwingAmount);
        _rightClaw.YRot = ClawTurn + Mth.Cos(swing + Mth.PI) * limbSwingAmount;
        _leftClaw.YRot = Fan * 2.0f + Mth.Cos(swing * 2.0f + Mth.PI * 1.5f) * Step * limbSwingAmount;
        _leftClaw.ZRot = Lean - Math.Abs(Mth.Sin(swing + Mth.PI * 1.5f) * Step) * limbSwingAmount;
    }

    private void MoveLegs(int pair, float fan, float swing, float phase, float amount)
    {
        float turn = fan - Mth.Cos(swing * 2.0f + phase) * Step * amount;
        float lift = LegLean - Math.Abs(Mth.Sin(swing + phase) * Step) * amount;
        _rightLegs[pair].YRot = turn;
        _leftLegs[pair].YRot = -turn;
        _rightLegs[pair].ZRot = -lift;
        _leftLegs[pair].ZRot = lift;
    }

    private static float GetRoll(HelmetCrab crab, float partialTicks)
    {
        if (crab.DeathTime <= 0)
            return 0.0f;
        float progress = Math.Clamp((crab.DeathTime + partialTicks - 1.0f) / RollTicks, 0.0f, 1.0f);
        float side = crab.Id % 4 >= 2 ? QuarterTurn : -QuarterTurn;
        return MathF.Sqrt(progress) * side * Mth.DegToRad;
    }
}

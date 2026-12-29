using ArcTwilightForest.Mobs.Monsters.Goblins;
using ArcTwilightForest.Rendering.Shapes;
using ConsolesForever.Client.Models;
using ConsolesForever.Entities;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Mobs;

internal sealed class UpperGoblinKnightModel : ShapeHumanoidModel
{
    private const float RidingLift = -Mth.PI / 5.0f;
    private const float SpearLift = -Mth.PI / 10.0f - Mth.PI * 0.66f;
    private const float ShieldSwing = 0.2f;
    private const float ShakeSpeed = 3.25f;
    private const float Shake = Mth.PI * 0.4f * Mth.DegToRad;
    private const float ShakeLean = 0.4f;

    private static readonly SwingCurve s_spear = new(10.0f, -15.0f);

    private readonly ModelPart _breastplate;
    private readonly ModelPart _shield;

    internal UpperGoblinKnightModel() : base("upper_goblin_knight")
    {
        _breastplate = Child(Body, "breastplate");
        _shield = Child(LeftArm, "shield");
    }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        var knight = (UpperGoblinKnight)entity;
        TurnHead(netHeadYaw, headPitch);
        SwingLegs(limbSwing, limbSwingAmount);
        float leftSwing = knight.HasShield ? ShieldSwing : limbSwingAmount;
        PoseArm(RightArm, Mth.Cos(limbSwing * Stride + Mth.PI) * limbSwingAmount);
        PoseArm(LeftArm, Mth.Cos(limbSwing * Stride) * leftSwing);
        if (knight.IsShieldDisabled)
            LeftArm.ZRot = Mth.Cos(knight.TickCount * ShakeSpeed) * Shake - ShakeLean;
        if (Riding)
            Sit();
        RightArm.XRot = RightArm.XRot * 0.5f + SpearLift;
        if (knight.IsSpearing)
            RightArm.XRot -= s_spear.Get(UpperGoblinKnight.SpearLength - knight.SpearTicks) * Mth.DegToRad;
        SwayArms(ageInTicks);
        LeftArm.ZRot = -LeftArm.ZRot;
        _shield.XRot = Mth.PI * 2.0f - LeftArm.XRot;
        _shield.Show = knight.HasShield;
        _breastplate.Show = knight.HasArmour;
    }

    private void Sit()
    {
        RightArm.XRot += RidingLift;
        LeftArm.XRot += RidingLift;
        RightLeg.XRot = 0.0f;
        LeftLeg.XRot = 0.0f;
    }
}

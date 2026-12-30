using System;
using ArcTwilightForest.Mobs.Bosses.Necromancy;
using ArcTwilightForest.Rendering.Shapes;
using ConsolesForever.Client.Models;
using ConsolesForever.Entities;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Mobs.Bosses;

internal sealed class LichModel : ShapeHumanoidModel
{
    private const float HalfTurn = Mth.PI / 2.0f;
    private const float CalmStride = 0.75f;
    private const float DyingStride = 1.5f;

    private readonly ModelPart _collar;
    private readonly ModelPart _cloak;

    internal LichModel() : base("lich")
    {
        _collar = Part("collar");
        _cloak = Part("cloak");
    }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        var lich = (Lich)entity;
        bool isDying = !lich.IsAlive();
        if (isDying)
        {
            limbSwing = lich.AnimationPosition;
            limbSwingAmount = Math.Min(lich.AnimationSpeed * DyingStride, 1.0f);
        }
        else
            limbSwingAmount *= CalmStride;

        base.SetupAnim(limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale, entity, skinAdjustments);
        if (lich.Phase == LichPhase.Melee)
        {
            LeftArm.XRot -= HalfTurn * 0.25f;
            RightArm.XRot -= Mth.Cos(limbSwing * Stride + Mth.PI) * limbSwingAmount * 0.75f + HalfTurn * 0.75f;
        }
        else
            Conjure(lich, isDying, ageInTicks);

        ShowParts(lich);
    }

    private void Conjure(Lich lich, bool isDying, float age)
    {
        float swing = Mth.Sin(AttackTime * Mth.PI);
        float left = 1.0f - AttackTime;
        float swell = Mth.Sin((1.0f - left * left) * Mth.PI);
        float lift = swing * 1.2f - swell * 0.4f;
        float spread = Mth.Cos(age * 0.26f) * 0.15f + 0.05f;
        float sway = Mth.Sin(age * 0.167f) * 0.15f;
        if (isDying)
        {
            LeftArm.XRot = 0.0f;
            LeftArm.YRot = 0.0f;
        }
        else
        {
            LeftArm.XRot = -Mth.PI - lift - sway;
            LeftArm.YRot = 0.1f - swing * 0.6f;
            LeftArm.ZRot = 0.5f - spread;
        }

        if (lich.GetMainHandItem().IsEmpty())
        {
            RightArm.XRot = 0.0f;
            RightArm.YRot = 0.0f;
            return;
        }

        RightArm.XRot = -HalfTurn - lift + sway;
        RightArm.YRot = swing * 0.6f - 0.1f;
        RightArm.ZRot = spread;
    }

    private void ShowParts(Lich lich)
    {
        bool hasBody = lich.DeathTime <= LichDeath.CrownFall;
        Head.Show = hasBody;
        Body.Show = hasBody;
        LeftArm.Show = hasBody;
        RightArm.Show = hasBody;
        LeftLeg.Show = hasBody;
        RightLeg.Show = hasBody;
        _collar.Show = hasBody && !lich.IsShadow;
        _cloak.Show = _collar.Show;
    }
}

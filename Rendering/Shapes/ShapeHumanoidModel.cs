using System.Collections.Generic;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Shapes;

internal class ShapeHumanoidModel : HumanoidModel
{
    protected const float Stride = 0.6662f;
    protected const float Swing = 1.4f;
    private const float HalfTurn = Mth.PI / 2.0f;
    private const float YoungBody = 0.5f;
    private const float YoungHead = 0.75f;
    private const float HeadDrop = 16.0f;
    private const float BodyDrop = 24.0f;

    private readonly Dictionary<string, ModelPart> _parts;
    private readonly ModelPart[] _body;
    private readonly RestPose _headRest;
    private readonly RestPose _bodyRest;
    private readonly RestPose _rightArmRest;
    private readonly RestPose _leftArmRest;
    private readonly RestPose _rightLegRest;
    private readonly RestPose _leftLegRest;

    internal ShapeHumanoidModel(string shape) : base(null, 0.0f, 0.0f, 0, 0, false, false, false)
    {
        _parts = ShapeReader.Read(shape, this);
        Head = Part("head");
        Hat = Part("hat");
        Body = Part("body");
        RightArm = Part("right_arm");
        LeftArm = Part("left_arm");
        RightLeg = Part("right_leg");
        LeftLeg = Part("left_leg");
        _headRest = new RestPose(Head);
        _bodyRest = new RestPose(Body);
        _rightArmRest = new RestPose(RightArm);
        _leftArmRest = new RestPose(LeftArm);
        _rightLegRest = new RestPose(RightLeg);
        _leftLegRest = new RestPose(LeftLeg);
        _parts.Remove("head");
        _parts.Remove("hat");
        _body = new ModelPart[_parts.Count];
        _parts.Values.CopyTo(_body, 0);
    }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        base.SetupAnim(limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale, entity, skinAdjustments);
        _headRest.Restore();
        _bodyRest.Restore();
        _rightArmRest.RestoreArm();
        _leftArmRest.RestoreArm();
        _rightLegRest.Restore();
        _leftLegRest.Restore();
        PosedArmourModel.CopyPose(Head, Hat);
    }

    public override void Render(Entity entity, float limbSwing, float limbSwingAmount, float ageInTicks,
        float netHeadYaw, float headPitch, float scale, bool useDisplayList)
    {
        if (!Young)
        {
            RenderHead(scale, useDisplayList);
            RenderBody(scale, useDisplayList);
            return;
        }

        GlStateManager.PushMatrix();
        GlStateManager.Scalef(YoungHead, YoungHead, YoungHead);
        GlStateManager.Translatef(0.0f, HeadDrop * scale, 0.0f);
        RenderHead(scale, useDisplayList);
        GlStateManager.PopMatrix();
        GlStateManager.PushMatrix();
        GlStateManager.Scalef(YoungBody, YoungBody, YoungBody);
        GlStateManager.Translatef(0.0f, BodyDrop * scale, 0.0f);
        RenderBody(scale, useDisplayList);
        GlStateManager.PopMatrix();
    }

    protected ModelPart Part(string name) => _parts[name];

    protected static ModelPart Child(ModelPart parent, string name) =>
        parent.Children.Find(child => child.Name == name) ?? throw new KeyNotFoundException(name);

    protected void TurnHead(float yaw, float pitch)
    {
        Head.YRot = yaw * Mth.DegToRad;
        Head.XRot = pitch * Mth.DegToRad;
        Hat.YRot = Head.YRot;
        Hat.XRot = Head.XRot;
    }

    protected void SwingLegs(float limbSwing, float limbSwingAmount)
    {
        RightLeg.XRot = Mth.Cos(limbSwing * Stride) * Swing * limbSwingAmount;
        LeftLeg.XRot = Mth.Cos(limbSwing * Stride + Mth.PI) * Swing * limbSwingAmount;
    }

    protected void SwingArms(float limbSwing, float limbSwingAmount, float ageInTicks)
    {
        PoseArm(RightArm, Mth.Cos(limbSwing * Stride + Mth.PI) * limbSwingAmount);
        PoseArm(LeftArm, Mth.Cos(limbSwing * Stride) * limbSwingAmount);
        SwayArms(ageInTicks);
    }

    protected static void PoseArm(ModelPart arm, float lift)
    {
        arm.XRot = lift;
        arm.YRot = 0.0f;
        arm.ZRot = 0.0f;
    }

    protected void RaiseArms(float ageInTicks)
    {
        float swing = Mth.Sin(AttackTime * Mth.PI);
        float remaining = 1.0f - AttackTime;
        float swell = Mth.Sin((1.0f - remaining * remaining) * Mth.PI);
        float lift = -HalfTurn - swing * 1.2f + swell * 0.4f;
        RightArm.XRot = lift;
        LeftArm.XRot = lift;
        RightArm.YRot = -(0.1f - swing * 0.6f);
        LeftArm.YRot = 0.1f - swing * 0.6f;
        RightArm.ZRot = 0.0f;
        LeftArm.ZRot = 0.0f;
        SwayArms(ageInTicks);
    }

    protected void SwayArms(float ageInTicks)
    {
        float spread = Mth.Cos(ageInTicks * 0.09f) * 0.05f + 0.05f;
        float lift = Mth.Sin(ageInTicks * 0.067f) * 0.05f;
        RightArm.ZRot += spread;
        LeftArm.ZRot -= spread;
        RightArm.XRot += lift;
        LeftArm.XRot -= lift;
    }

    private void RenderHead(float scale, bool useDisplayList)
    {
        Head.Render(scale, useDisplayList, false);
        Hat.Render(scale, useDisplayList, false);
    }

    private void RenderBody(float scale, bool useDisplayList)
    {
        foreach (ModelPart part in _body)
            part.Render(scale, useDisplayList, false);
    }
}

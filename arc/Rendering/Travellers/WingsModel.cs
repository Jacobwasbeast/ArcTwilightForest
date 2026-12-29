using System;
using Arc.Api.Attachments;
using ArcTwilightForest.Rendering.Armour;
using ConsolesForever.Client;
using ConsolesForever.Client.Models;
using ConsolesForever.Entities;
using ConsolesForever.Packs;

namespace ArcTwilightForest.Rendering.Travellers;

internal sealed class WingsModel : ForestArmourModel
{
    private const float Grow = 0.25f;
    private const float SideShrink = 0.01f;
    private const float FeatherMiddle = -0.5f;
    private const float FeatherGap = 0.002f;
    private const float CrouchDrop = 2.0f;
    private const float Shoulder = 1.0f;
    private const int LeftColumn = 64;
    private const int RightColumn = 98;
    private const int SheetWidth = 128;
    private const int SheetHeight = 32;

    private static readonly PieceBox[] s_feathers =
    {
        new(0, 21, 0.0f, 0.0f, -2.0f, 1, 9, 2),
        new(6, 21, 0.0f, 0.0f, -1.0f, 1, 9, 2),
        new(12, 21, 0.0f, 0.0f, -1.0f, 1, 9, 2),
        new(18, 21, 0.0f, 0.0f, -1.0f, 1, 8, 2),
        new(24, 21, 0.0f, 0.0f, -1.0f, 1, 7, 2)
    };

    private static readonly PiecePose[] s_roots =
    {
        new(0.0f, -1.0f, 10.0f, 30.0f),
        new(0.0f, 0.0f, 7.8f, 20.0f),
        new(0.0f, 0.3f, 6.3f, 10.0f),
        new(0.0f, 0.3f, 5.1f),
        new(0.0f, 0.1f, 4.0f, -10.0f)
    };

    private static readonly AttachmentType<WingPose> s_pose = AttachmentRegistry
        .Create<WingPose>(TwilightRegistry.Id("wing_pose")).InitialValue(() => new WingPose()).Register();

    private readonly ModelPart _right;
    private readonly ModelPart _left;
    private readonly ModelPart[] _rightFeathers = new ModelPart[s_feathers.Length];
    private readonly ModelPart[] _leftFeathers = new ModelPart[s_feathers.Length];

    internal WingsModel(bool hasWings, bool hasBelt) : base(Grow)
    {
        TexWidth = SheetWidth;
        TexHeight = SheetHeight;
        Body.Cubes.Clear();
        RightLeg.Cubes.Clear();
        LeftLeg.Cubes.Clear();
        if (hasWings)
        {
            _left = AddWing(LeftColumn, Shoulder, _leftFeathers);
            _right = AddWing(RightColumn, -Shoulder, _rightFeathers);
        }

        if (hasBelt)
            AddBelt();
        CompileSkinnedDrawlist();
    }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        base.SetupAnim(limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale, entity,
            skinAdjustments);
        if (_right == null || entity is not LivingEntity wearer)
            return;
        WingPose pose = wearer.Attachments().GetOrCreate(s_pose);
        pose.Move(WingBeats.Find(wearer, limbSwingAmount), ageInTicks);
        _right.XRot = _left.XRot = pose.Lift;
        _right.YRot = pose.RightTurn;
        _left.YRot = pose.LeftTurn;
        _right.ZRot = pose.Roll;
        _left.ZRot = -pose.Roll;
        _right.Y = _left.Y = wearer.IsSneaking() ? Shoulder + CrouchDrop : Shoulder;
        SpreadFeathers(FindDistance(wearer));
    }

    private static float FindDistance(LivingEntity wearer)
    {
        Entity viewer = Minecraft.GetInstance().CameraEntity;
        return viewer == null ? 1.0f : MathF.Max(1.0f, MathF.Sqrt((float)viewer.DistanceToSqr(wearer)));
    }

    private void SpreadFeathers(float distance)
    {
        for (int i = 0; i < s_feathers.Length; ++i)
        {
            float offset = (i + 1) * distance * FeatherGap;
            _leftFeathers[i].X = FeatherMiddle + offset;
            _rightFeathers[i].X = FeatherMiddle - offset;
        }
    }

    private ModelPart AddWing(int column, float side, ModelPart[] feathers)
    {
        bool isMirrored = side > 0.0f;
        ModelPart wing = AddPiece(Body,
            new PieceBox(column, 9, FeatherMiddle, -1.0f, 0.0f, 1, 2, 10) { IsMirrored = isMirrored }, 0.0f,
            new PiecePose(side, Shoulder, 0.0f));
        for (int i = 0; i < feathers.Length; ++i)
            feathers[i] = AddPiece(wing,
                s_feathers[i] with { U = column + s_feathers[i].U, IsMirrored = isMirrored }, 0.0f, s_roots[i]);
        return wing;
    }

    private void AddBelt()
    {
        AddPiece(Body, new PieceBox(8, 9, -2.0f, -2.0f, 0.0f, 4, 4, 1), 0.0f, new PiecePose(0.0f, 10.0f, -2.75f));
        AddPiece(Body, new PieceBox(0, 9, -3.0f, -1.0f, 0.0f, 3, 2, 1), 0.0f, new PiecePose(-1.75f, 10.0f, -2.5f));
        AddPiece(Body, new PieceBox(18, 9, 0.0f, -1.0f, 0.0f, 3, 2, 1), 0.0f, new PiecePose(1.75f, 10.0f, -2.5f));
        AddPiece(Body, new PieceBox(0, 3, -1.0f, -1.0f, 0.0f, 1, 2, 4), -SideShrink,
            new PiecePose(-3.75f, 10.0f, -2.0f));
        AddPiece(Body, new PieceBox(16, 3, 0.0f, -1.0f, 0.0f, 1, 2, 4), -SideShrink,
            new PiecePose(3.75f, 10.0f, -2.0f));
        AddPiece(Body, new PieceBox(2, 0, -4.5f, -1.0f, 0.0f, 9, 2, 1), 0.0f, new PiecePose(0.0f, 10.0f, 1.5f));
    }
}

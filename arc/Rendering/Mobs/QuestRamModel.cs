using ArcTwilightForest.Mobs.Animals;
using ArcTwilightForest.Rendering.Shapes;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Mobs;

internal sealed class QuestRamModel : ShapeModel
{
    private const int ColourCount = 16;
    private const float HeadZ = -11.0f;
    private const float BackLegZ = 9.0f;
    private const float FrontLegZ = -11.0f;
    private const float WoolDepth = 2.0f;

    private static readonly int[] s_order = { 0, 8, 7, 15, 14, 1, 4, 5, 13, 3, 9, 11, 10, 2, 6, 12 };

    private readonly ModelPart _head;
    private readonly ModelPart _neck;
    private readonly ModelPart _frontTorso;
    private readonly ModelPart _backTorso;
    private readonly ModelPart _leftFrontLeg;
    private readonly ModelPart _rightFrontLeg;
    private readonly ModelPart _leftBackLeg;
    private readonly ModelPart _rightBackLeg;
    private readonly ModelPart[] _wool = new ModelPart[ColourCount];

    internal QuestRamModel() : base("quest_ram", null)
    {
        _head = Part("head");
        _neck = Part("neck");
        _frontTorso = Part("front_torso");
        _backTorso = Part("back_torso");
        _leftFrontLeg = Part("left_front_leg");
        _rightFrontLeg = Part("right_front_leg");
        _leftBackLeg = Part("left_back_leg");
        _rightBackLeg = Part("right_back_leg");
        for (int i = 0; i < ColourCount; ++i)
            _wool[i] = Part("segment" + i);
    }

    public override void PrepareMobModel(LivingEntity entity, float limbSwing, float limbSwingAmount,
        float partialTicks)
    {
        var ram = (QuestRam)entity;
        int count = ram.ColourCount;
        _head.Z = HeadZ - count;
        _neck.Z = HeadZ - count;
        _frontTorso.Z = -count;
        _backTorso.Z = count;
        _leftBackLeg.Z = BackLegZ + count;
        _rightBackLeg.Z = BackLegZ + count;
        _leftFrontLeg.Z = FrontLegZ - count;
        _rightFrontLeg.Z = FrontLegZ - count;
        float offset = -count;
        foreach (int colour in s_order)
        {
            _wool[colour].Show = false;
            if (!ram.HasColour(colour))
                continue;
            _wool[colour].Z = offset;
            offset += WoolDepth;
        }
    }

    public override void Render(Entity entity, float limbSwing, float limbSwingAmount, float ageInTicks,
        float netHeadYaw, float headPitch, float scale, bool useDisplayList)
    {
        base.Render(entity, limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale, useDisplayList);
        var ram = (QuestRam)entity;
        for (int colour = 0; colour < ColourCount; ++colour)
        {
            if (!ram.HasColour(colour))
                continue;
            float[] shade = DyeColor.FromBlockData(colour).TextureDiffuseColors;
            GlStateManager.Color4f(shade[0], shade[1], shade[2], 1.0f);
            _wool[colour].Show = true;
            _wool[colour].Render(scale, useDisplayList, false);
            _wool[colour].Show = false;
        }

        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
    }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        _head.XRot = headPitch * Mth.DegToRad;
        _head.YRot = netHeadYaw * Mth.DegToRad;
        _neck.YRot = _head.YRot;
        float reach = Swing * limbSwingAmount * 0.5f;
        float step = Mth.Cos(limbSwing * Stride) * reach;
        float counterStep = Mth.Cos(limbSwing * Stride + Mth.PI) * reach;
        _leftFrontLeg.XRot = step;
        _rightFrontLeg.XRot = counterStep;
        _leftBackLeg.XRot = counterStep;
        _rightBackLeg.XRot = step;
    }
}

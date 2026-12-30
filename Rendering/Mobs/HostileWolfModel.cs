using ArcTwilightForest.Rendering.Shapes;
using ConsolesForever.Client.Models;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Mobs;

internal sealed class HostileWolfModel : FourLeggedModel
{
    private readonly ModelPart _tail;

    internal HostileWolfModel() : base("hostile_wolf", default) => _tail = Part("tail");

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        base.SetupAnim(limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale, entity, skinAdjustments);
        _tail.XRot = ageInTicks;
        _tail.YRot = ((Mob)entity).IsAggressive() ? 0.0f : Mth.Cos(limbSwing * Stride) * Swing * limbSwingAmount;
    }
}

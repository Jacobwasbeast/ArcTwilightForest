using System;
using ConsolesForever.Entities;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Mobs.Ice;

internal sealed class StableIceCoreModel : SpikedModel
{
    private const float Fan = Mth.PI / 8.0f;
    private const float TipHeight = 9.5f;
    private const float TipReach = 3.0f;

    internal StableIceCoreModel() : base("unstable_ice_core")
    {
    }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        float turn = ageInTicks / 5.0f;
        for (int i = 0; i < SpikeCount; ++i)
        {
            Spikes[i].YRot = Mth.PI / 2.0f + MathF.Sin(turn) * 0.5f;
            Spikes[i].XRot = turn + i * Fan;
            Spikes[i].ZRot = MathF.Cos(i / 5.0f) / 4.0f;
            Tips[i].Y = TipHeight + MathF.Sin((i + ageInTicks) / 3.0f) * TipReach;
        }
    }
}

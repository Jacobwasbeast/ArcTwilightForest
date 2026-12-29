using System;
using ConsolesForever.Client.Models;
using ConsolesForever.Entities;
using ConsolesForever.Packs;

namespace ArcTwilightForest.Rendering.Mobs.Ice;

internal sealed class UnstableIceCoreModel : SpikedModel
{
    private const float Orbit = 3.0f;
    private const float Height = 5.0f;
    private const float TipHeight = 10.0f;

    internal UnstableIceCoreModel() : base("unstable_ice_core")
    {
    }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        float turn = ageInTicks / 5.0f;
        for (int i = 0; i < SpikeCount; ++i)
        {
            ModelPart spike = Spikes[i];
            spike.YRot = turn + i * 2.5f;
            spike.XRot = MathF.Sin(turn) / 4.0f + i * 5.0f;
            spike.ZRot = MathF.Cos(turn) / 4.0f + i * 3.0f;
            float slowness = Math.Max(i, 1);
            float orbit = ageInTicks / slowness;
            spike.X = MathF.Cos(orbit) * Orbit;
            spike.Y = Height + MathF.Sin(orbit) * Orbit;
            spike.Z = MathF.Sin(orbit) * Orbit;
            Tips[i].Y = TipHeight + MathF.Sin((i + ageInTicks) / slowness) * Orbit;
        }
    }
}

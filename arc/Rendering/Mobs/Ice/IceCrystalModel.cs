using System;
using ConsolesForever.Entities;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Mobs.Ice;

internal sealed class IceCrystalModel : SpikedModel
{
    private const float Fan = Mth.PI / 8.0f;
    private const int Groups = 4;

    internal IceCrystalModel() : base("ice_crystal")
    {
    }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        float turn = ageInTicks / 5.0f;
        for (int i = 0; i < SpikeCount; ++i)
        {
            float lead = (i % Groups) switch { 0 => 1.0f, 2 => -1.0f, _ => 0.0f };
            Spikes[i].XRot = MathF.Sin(turn) / 4.0f + i * Fan;
            Spikes[i].YRot = turn + lead;
            Spikes[i].ZRot = MathF.Cos(turn) / 4.0f;
        }
    }
}

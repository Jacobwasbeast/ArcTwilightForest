using ArcTwilightForest.Rendering.Shapes;
using ConsolesForever.Client.Models;
using ConsolesForever.Entities;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Mobs;

internal sealed class MosquitoSwarmModel : ShapeModel
{
    private const int Groups = 6;

    private readonly ModelPart _core;
    private readonly ModelPart[] _groups = new ModelPart[Groups];

    internal MosquitoSwarmModel() : base("mosquito_swarm", null)
    {
        _core = Part("core");
        for (int i = 0; i < Groups; ++i)
            _groups[i] = Child(_core, "group_" + (i + 1));
    }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        float slow = ageInTicks / 5.0f;
        float fast = ageInTicks / 2.0f;
        float sway = Mth.Cos(slow) / 4.0f;
        float tilt = Mth.Cos(ageInTicks / 4.0f) / 2.0f;
        float roll = Mth.Sin(ageInTicks / 6.0f) / 2.0f;
        Turn(_core, Mth.Sin(slow) / 4.0f, slow, sway);
        Turn(_groups[0], roll, fast, sway);
        Turn(_groups[1], slow, Mth.Sin(fast) / 3.0f, sway);
        Turn(_groups[2], tilt, Mth.Sin(ageInTicks / 7.0f) / 3.0f, slow);
        Turn(_groups[3], fast, Mth.Sin(slow) / 4.0f, roll);
        Turn(_groups[4], sway, sway, fast);
        Turn(_groups[5], tilt, slow, Mth.Cos(ageInTicks / 7.0f) / 3.0f);
    }

    private static void Turn(ModelPart part, float x, float y, float z)
    {
        part.XRot = x;
        part.YRot = y;
        part.ZRot = z;
    }
}

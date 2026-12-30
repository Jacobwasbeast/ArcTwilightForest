using ArcTwilightForest.Rendering.Shapes;
using ConsolesForever.Client.Models;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Mobs.Bosses;

internal sealed class HydraHeadModel : ShapeModel
{
    private const float Texel = 0.0625f;
    private const float MouthLift = Mth.PI / 12.0f;
    private const float WidestMouth = Mth.PI / 3.0f;

    private readonly ModelPart _head;
    private readonly ModelPart _jaw;

    internal HydraHeadModel() : base("hydra_head", null)
    {
        _head = Part("head");
        _jaw = Child(_head, "jaw");
    }

    internal void Draw(float yaw, float pitch, float mouth)
    {
        _head.YRot = yaw * Mth.DegToRad;
        _head.XRot = pitch * Mth.DegToRad - mouth * MouthLift;
        _jaw.XRot = mouth * WidestMouth;
        _head.Render(Texel, true, false);
    }
}

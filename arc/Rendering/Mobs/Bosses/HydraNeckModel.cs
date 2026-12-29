using ArcTwilightForest.Rendering.Shapes;
using ConsolesForever.Client.Models;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Mobs.Bosses;

internal sealed class HydraNeckModel : ShapeModel
{
    private const float Texel = 0.0625f;

    private readonly ModelPart _neck;

    internal HydraNeckModel() : base("hydra_neck", null) => _neck = Part("neck");

    internal void Draw(float yaw, float pitch)
    {
        _neck.YRot = yaw * Mth.DegToRad;
        _neck.XRot = pitch * Mth.DegToRad;
        _neck.Render(Texel, true, false);
    }
}

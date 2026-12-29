using ArcTwilightForest.Rendering.Shapes;
using ConsolesForever.Client;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Core;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Trophies;

internal abstract class TrophyModel : ShapeModel
{
    protected const float Texel = 0.0625f;

    protected TrophyModel(string shape) : base(shape, null)
    {
    }

    internal abstract void Draw(float turn, float mouth, TransformType place, float time);

    protected static void Turn(ModelPart part, float turn)
    {
        part.YRot = turn * Mth.DegToRad;
        part.XRot = 0.0f;
    }

    protected static void Bind(ResourceLocation texture) => Minecraft.GetInstance().Textures.BindTexture(texture);
}

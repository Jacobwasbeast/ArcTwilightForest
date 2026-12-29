using ConsolesForever.Client.Models;
using ConsolesForever.Core;

namespace ArcTwilightForest.Rendering.Critters;

internal abstract class CritterModel : Model
{
    protected const float Scale = 0.0625f;

    protected CritterModel(string texture, int width, int height)
    {
        Texture = new ResourceLocation(TwilightForestMod.Id, "entity/" + texture);
        TexWidth = width;
        TexHeight = height;
    }

    internal ResourceLocation Texture { get; }

    protected ModelPart AddPart(int u, int v, float x, float y, float z, int width, int height, int depth)
    {
        var part = new ModelPart(this, u, v);
        part.AddBox(x, y, z, width, height, depth);
        return part;
    }
}

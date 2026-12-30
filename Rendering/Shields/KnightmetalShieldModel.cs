using ConsolesForever.Client.Models;

namespace ArcTwilightForest.Rendering.Shields;

internal sealed class KnightmetalShieldModel : Model
{
    private const int TextureWidth = 64;
    private const int TextureHeight = 32;
    private const float Scale = 0.0625f;

    private readonly ModelPart _plate;
    private readonly ModelPart _handle;

    internal KnightmetalShieldModel()
    {
        TexWidth = TextureWidth;
        TexHeight = TextureHeight;
        _plate = new ModelPart(this, 0, 0);
        _plate.AddBox(-6.0f, -11.0f, -2.5f, 12, 20, 2);
        _handle = new ModelPart(this, 28, 0);
        _handle.AddBox(-1.0f, -3.0f, -0.5f, 2, 6, 6);
    }

    internal void Draw()
    {
        _plate.Render(Scale, true, false);
        _handle.Render(Scale, true, false);
    }
}

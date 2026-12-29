using ArcTwilightForest.Rendering.Mobs;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Trophies;

internal sealed class HydraTrophyModel : TrophyModel
{
    private const float Size = 0.25f;
    private const float ItemSize = 0.9f;
    private const float IconReach = 0.75f;
    private const float WidestMouth = Mth.PI / 3.0f;

    private static readonly ResourceLocation s_texture = MobTextures.Find("hydra4");

    private readonly ModelPart _head;
    private readonly ModelPart _jaw;

    internal HydraTrophyModel() : base("hydra_head")
    {
        _head = Part("head");
        _jaw = Child(_head, "jaw");
    }

    internal override void Draw(float turn, float mouth, TransformType place, float time)
    {
        bool isItem = place != TransformType.None;
        float size = isItem ? Size * ItemSize : Size;
        GlStateManager.Scalef(size, size, size);
        GlStateManager.Translatef(0.0f, -1.0f,
            (place == TransformType.GUI ? IconReach : 0.0f) - (isItem ? 1.0f : 0.0f));
        Turn(_head, turn);
        _jaw.XRot = mouth * WidestMouth;
        Bind(s_texture);
        _head.Render(Texel, true, false);
    }
}

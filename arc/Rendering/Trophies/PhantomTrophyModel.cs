using ArcTwilightForest.Rendering.Mobs;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;

namespace ArcTwilightForest.Rendering.Trophies;

internal sealed class PhantomTrophyModel : TrophyModel
{
    private const float HelmetSize = 1.1f;
    private const float IconSize = 16.0f / 17.0f;
    private const float IconRise = -0.065f;
    private const float IconHelmetDrop = 0.3f;
    private const float HeadDrop = 0.25f;
    private const float HelmetDrop = 0.05f;

    private static readonly ResourceLocation s_skull = MobTextures.Find("phantomskeleton");
    private static readonly ResourceLocation s_helmet = new(TwilightForestMod.Id, "models/armor/phantom_layer_1");

    private readonly ModelPart _head;
    private readonly ModelPart _helmet;

    internal PhantomTrophyModel() : base("knight_phantom_trophy")
    {
        _head = Part("head");
        _helmet = Part("helmet");
    }

    internal override void Draw(float turn, float mouth, TransformType place, float time)
    {
        Turn(_head, turn);
        Turn(_helmet, turn);
        if (place == TransformType.GUI)
        {
            Scale(IconSize);
            GlStateManager.Translatef(0.0f, IconRise, 0.0f);
            GlStateManager.PushMatrix();
            GlStateManager.Translatef(0.0f, IconHelmetDrop, 0.0f);
            Draw(_helmet, s_helmet);
            GlStateManager.PopMatrix();
            Scale(1.0f / HelmetSize);
            GlStateManager.Translatef(0.0f, HeadDrop, 0.0f);
            Draw(_head, s_skull);
            return;
        }

        GlStateManager.Translatef(0.0f, HeadDrop, 0.0f);
        Draw(_head, s_skull);
        Scale(HelmetSize);
        GlStateManager.Translatef(0.0f, HelmetDrop, 0.0f);
        Draw(_helmet, s_helmet);
    }

    private static void Scale(float size) => GlStateManager.Scalef(size, size, size);

    private static void Draw(ModelPart part, ResourceLocation texture)
    {
        Bind(texture);
        part.Render(Texel, true, false);
    }
}

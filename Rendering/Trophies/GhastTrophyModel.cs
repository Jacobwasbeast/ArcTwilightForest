using ArcTwilightForest.Rendering.Mobs.Bosses;
using ArcTwilightForest.Rendering.Mobs;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;

namespace ArcTwilightForest.Rendering.Trophies;

internal sealed class GhastTrophyModel : TrophyModel
{
    private const float Size = 0.5f;
    private const float Pace = 4.5f;

    private static readonly ResourceLocation s_texture = MobTextures.Find("towerghast");

    private readonly ModelPart _body;
    private readonly GhastTentacles _tentacles;

    internal GhastTrophyModel() : base("ur_ghast")
    {
        _body = Part("body");
        _tentacles = new GhastTentacles(_body);
    }

    internal override void Draw(float turn, float mouth, TransformType place, float time)
    {
        if (place == TransformType.None)
            GlStateManager.Translatef(0.0f, -1.0f, 0.0f);
        GlStateManager.Scalef(Size, Size, Size);
        Turn(_body, turn);
        _tentacles.Wave(time * Pace);
        Bind(s_texture);
        _body.Render(Texel, true, false);
    }
}

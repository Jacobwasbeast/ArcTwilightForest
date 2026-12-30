using ArcTwilightForest.Rendering.Critters;
using ArcTwilightForest.Rendering.Mobs;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;

namespace ArcTwilightForest.Rendering.Trophies;

internal sealed class RamTrophyModel : TrophyModel
{
    private const float Size = 0.67f;
    private const float Drop = 0.5f;
    private const float ItemReach = 0.5f;
    private const float BlockReach = 0.67f;
    private const float LinesSize = 1.025f;

    private static readonly ResourceLocation s_texture = MobTextures.Find("questram");
    private static readonly ResourceLocation s_lines = MobTextures.Find("questram_lines");

    private readonly ModelPart _head;

    internal RamTrophyModel() : base("quest_ram") => _head = Part("head");

    internal override void Draw(float turn, float mouth, TransformType place, float time)
    {
        GlStateManager.Scalef(Size, Size, Size);
        GlStateManager.Translatef(0.0f, Drop, place == TransformType.None ? BlockReach : ItemReach);
        Turn(_head, turn);
        Bind(s_texture);
        _head.Render(Texel, true, false);
        GlStateManager.Scalef(LinesSize, LinesSize, LinesSize);
        Bind(s_lines);
        GlowingPass.Begin(1.0f);
        _head.Render(Texel, true, false);
        GlowingPass.End(null);
    }
}

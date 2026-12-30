using System;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;

namespace ArcTwilightForest.Rendering.Caskets;

internal sealed class CasketModel : Model
{
    private const int TextureSize = 64;
    private const float Scale = 0.0625f;

    private readonly ModelPart _lid;
    private readonly ModelPart[] _base;

    internal CasketModel()
    {
        TexWidth = TextureSize;
        TexHeight = TextureSize;
        _lid = AddPart(0, 0, -8, -8, -13, 16, 10, 14);
        _lid.SetPos(0.0f, -6.0f, 6.0f);
        _base = new[]
        {
            AddPart(1, 28, -7, -10, -2, 14, 10, 8), AddPart(0, 26, -7, -10, -6, 1, 6, 4),
            AddPart(40, 26, 6, -10, -6, 1, 6, 4), AddPart(0, 56, -7, -4, -6, 14, 4, 4)
        };
    }

    internal static ResourceLocation SkullChest { get; } = Find("skull_chest");

    internal static ResourceLocation[] Keepsakes { get; } =
        { Find("keepsake_casket_0"), Find("keepsake_casket_1"), Find("keepsake_casket_2") };

    internal void Draw(float openness, bool useDisplayList)
    {
        float closed = 1.0f - openness;
        _lid.XRot = (1.0f - closed * closed * closed) * -MathF.PI / 2.0f;
        GlStateManager.DisableCull();
        _lid.Render(Scale, useDisplayList, false);
        foreach (ModelPart part in _base)
            part.Render(Scale, useDisplayList, false);
        GlStateManager.EnableCull();
    }

    private static ResourceLocation Find(string name) => new(TwilightForestMod.Id, "entity/casket/" + name);

    private ModelPart AddPart(int u, int v, float x, float y, float z, int width, int height, int depth)
    {
        var part = new ModelPart(this, u, v);
        part.AddBox(x, y, z, width, height, depth);
        return part;
    }
}

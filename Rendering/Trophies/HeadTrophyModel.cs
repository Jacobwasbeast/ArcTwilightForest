using System;
using ArcTwilightForest.Rendering.Mobs;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;

namespace ArcTwilightForest.Rendering.Trophies;

internal sealed class HeadTrophyModel : TrophyModel
{
    private readonly ModelPart[] _parts;
    private readonly ResourceLocation _texture;

    internal HeadTrophyModel(string shape, string texture, params string[] parts) : base(shape)
    {
        _texture = MobTextures.Find(texture);
        _parts = Array.ConvertAll(parts, Part);
    }

    internal float Size { get; init; } = 1.0f;
    internal float Lift { get; init; }
    internal float Reach { get; init; }

    internal override void Draw(float turn, float mouth, TransformType place, float time)
    {
        GlStateManager.Scalef(Size, Size, Size);
        GlStateManager.Translatef(0.0f, Lift, Reach);
        Bind(_texture);
        foreach (ModelPart part in _parts)
        {
            Turn(part, turn);
            part.Render(Texel, true, false);
        }
    }
}

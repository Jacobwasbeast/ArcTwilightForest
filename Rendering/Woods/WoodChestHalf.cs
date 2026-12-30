using System;
using ConsolesForever.Client.Models;

namespace ArcTwilightForest.Rendering.Woods;

internal sealed class WoodChestHalf : Model
{
    private const int TextureSize = 64;
    private const int BaseArt = 19;
    private const float Scale = 0.0625f;
    private const float LidHeight = 9.0f;
    private const float LidDepth = 1.0f;
    private const int Depth = 14;
    private const int BaseHeight = 10;
    private const int LidThickness = 5;

    private readonly ModelPart _base;
    private readonly ModelPart _lid;
    private readonly ModelPart _lock;

    internal WoodChestHalf(float left, int width, float lockLeft, int lockWidth)
    {
        TexWidth = TextureSize;
        TexHeight = TextureSize;
        _base = new ModelPart(this, 0, BaseArt);
        _base.AddBox(left, 0.0f, LidDepth, width, BaseHeight, Depth);
        _lid = new ModelPart(this, 0, 0);
        _lid.AddBox(left, 0.0f, 0.0f, width, LidThickness, Depth);
        _lid.SetPos(0.0f, LidHeight, LidDepth);
        _lock = new ModelPart(this, 0, 0);
        _lock.AddBox(lockLeft, -2.0f, Depth, lockWidth, 4, 1);
        _lock.SetPos(0.0f, LidHeight, LidDepth);
    }

    internal void Draw(float openness, bool useDisplayList)
    {
        float closed = 1.0f - openness;
        _lid.XRot = (1.0f - closed * closed * closed) * -MathF.PI / 2.0f;
        _lock.XRot = _lid.XRot;
        _lid.Render(Scale, useDisplayList, false);
        _lock.Render(Scale, useDisplayList, false);
        _base.Render(Scale, useDisplayList, false);
    }
}

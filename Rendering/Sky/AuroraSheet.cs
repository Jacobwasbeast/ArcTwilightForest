using System;
using ArcTwilightForest.Geometry;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Util.Io;

namespace ArcTwilightForest.Rendering.Sky;

internal sealed class AuroraSheet
{
    internal const int Texels = 128;
    internal const float Width = Texels * Grain;

    private const float Grain = 24.0f;
    private const float Stretch = 1.0f / 512.0f;
    private const float Drift = 22.5f / 24000.0f;
    private const float BandWidth = 0.2f;
    private const float Falloff = 2.5f;
    private const float Brightest = 0.5f;
    private const int ShrinkFilter = 1;
    private const int GrowFilter = 2;
    private const int Linear = 1;
    private const int White = unchecked((int)0xFFFFFF00);

    private readonly int[] _pixels = new int[Texels * Texels];
    private int _texture = -1;
    private int _row;
    private bool _isStale;

    internal void Fill(double x, double z, long time)
    {
        for (int row = 0; row < Texels; ++row)
            Advance(x, z, time);
    }

    internal void Advance(double x, double z, long time)
    {
        int worldZ = Nearest(z, _row);
        for (int column = 0; column < Texels; ++column)
        {
            float noise = Math.Abs(SimplexNoise.Sample(Nearest(x, column) * Grain * Stretch, worldZ * Grain * Stretch,
                time * Drift));
            float glow = noise < BandWidth ? Brightest - noise * Falloff : 0.0f;
            _pixels[_row * Texels + column] = White | (int)(glow / Brightest * byte.MaxValue);
        }

        _row = (_row + 1) % Texels;
        _isStale |= _row == 0;
    }

    internal void Bind(Textures textures)
    {
        if (_texture == -1)
        {
            _texture = textures.GetTexture(new BufferedImage(Texels, Texels, 0), TextureFormat.RGBA8, false);
            _isStale = true;
        }

        if (_isStale)
        {
            textures.ReplaceTextureDirect(_pixels, Texels, Texels, _texture);
            _isStale = false;
        }

        GlStateManager.BindTexture(_texture);
        GlStateManager.TexParameteri(ShrinkFilter, Linear);
        GlStateManager.TexParameteri(GrowFilter, Linear);
    }

    private static int Nearest(double middle, int index)
    {
        int center = (int)Math.Floor(middle / Grain);
        return center + ((index - center + Texels / 2) % Texels + Texels) % Texels - Texels / 2;
    }
}

using System;

namespace ArcTwilightForest.Rendering.Aurora;

internal static class Hue
{
    private const int SectorCount = 6;

    internal static int ToColor(float hue, float saturation, float value)
    {
        float turned = (hue - MathF.Floor(hue)) * SectorCount;
        int sector = (int)turned;
        float part = turned - sector;
        float low = value * (1.0f - saturation);
        float falling = value * (1.0f - part * saturation);
        float rising = value * (1.0f - (1.0f - part) * saturation);
        return sector switch
        {
            0 => Pack(value, rising, low),
            1 => Pack(falling, value, low),
            2 => Pack(low, value, rising),
            3 => Pack(low, falling, value),
            4 => Pack(rising, low, value),
            _ => Pack(value, low, falling)
        };
    }

    private static int Pack(float red, float green, float blue) => Scale(red) << 16 | Scale(green) << 8 | Scale(blue);

    private static int Scale(float part) => (int)(part * 255.0f + 0.5f) & 0xFF;
}

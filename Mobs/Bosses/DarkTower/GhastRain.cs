using System;

namespace ArcTwilightForest.Mobs.Bosses.DarkTower;

internal static class GhastRain
{
    private const float Growth = 0.1f;
    private const float Fade = 0.02f;

    private static bool s_isFed;

    internal static float Strength { get; private set; }

    internal static void Feed() => s_isFed = true;

    internal static void Tick()
    {
        Strength = s_isFed ? Math.Min(1.0f, Strength + Growth) : Math.Max(0.0f, Strength - Fade);
        s_isFed = false;
    }
}

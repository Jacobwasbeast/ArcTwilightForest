using System;
using Arc;
using ArcTwilightForest.Mobs.Bosses.DarkTower;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(WeatherRenderer))]
public static class GhastRainHooks
{
    [WrapCall("TickRain", "Level::GetRainLevel")]
    public static bool MeasuringRain(Level level, ref float partialTick, ref float result)
    {
        if (GhastRain.Strength <= 0.0f)
            return true;
        result = Math.Max(level.GetRainLevel(partialTick), GhastRain.Strength);
        return false;
    }
}

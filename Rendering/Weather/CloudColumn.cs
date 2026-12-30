using ArcTwilightForest.Clouds;

namespace ArcTwilightForest.Rendering.Weather;

internal readonly record struct CloudColumn(int X, int Z, int Bottom, int Top, CloudRain Falling, CloudWeather Weather);

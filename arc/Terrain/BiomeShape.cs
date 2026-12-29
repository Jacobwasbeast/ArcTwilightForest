using System;

namespace ArcTwilightForest.Terrain;

internal readonly struct BiomeShape
{
    private const double Falloff = -0.4;

    internal BiomeShape(double depth, double scale, double weight = 1.0)
    {
        DepthWeight = weight * Math.Exp(depth * Falloff);
        ScaleWeight = weight * Math.Exp(scale * Falloff);
        Depth = depth * DepthWeight;
        Scale = scale * ScaleWeight;
    }

    internal double Depth { get; }
    internal double DepthWeight { get; }
    internal double Scale { get; }
    internal double ScaleWeight { get; }

    internal static BiomeShape Of(ForestBiome biome) => s_shapes[(int)biome];

    private static readonly BiomeShape[] s_shapes =
    {
        new(0.05, 1.15), new(0.1, 1.25, 0.5), new(0.1, 1.125), new(-0.8, 3.9), new(0.0, 1.75), new(-0.5, 4.0),
        new(12.0, 0.75), new(0.2, 1.25), new(-0.75, 4.15), new(-0.7, 4.2), new(-0.05, 1.75),
        new(3.0, 2.25, 0.135), new(-2.2, 2.0), new(0.0, 2.0), new(-0.05, 2.0), new(0.0, 2.45, 0.5),
        new(0.0, 2.25), new(-0.1, 0.001, 1.35), new(-0.6, 1.7), new(5.5, 1.75, 1.15)
    };
}

using System;
using ConsolesForever.Blocks;
using ConsolesForever.Core;

namespace ArcTwilightForest.Bushes;

internal static class BushShape
{
    private const int FullAge = 2;
    private static readonly AABB s_full = AABB.NewPermanent(0.0, 0.0, 0.0, 1.0, 1.0, 1.0);

    private static readonly AABB[] s_bare =
    {
        AABB.NewPermanent(0.25, 0.0, 0.25, 0.75, 0.5, 0.75), AABB.NewPermanent(0.125, 0.0, 0.125, 0.875, 0.75, 0.875)
    };

    private static readonly AABB[] s_snowy =
    {
        AABB.NewPermanent(0.25, 0.0, 0.25, 0.75, 0.625, 0.75),
        AABB.NewPermanent(0.125, 0.0, 0.125, 0.875, 0.875, 0.875)
    };

    private static readonly AABB[] s_layers = MakeLayers();

    internal static bool IsFull(int age) => age >= FullAge;

    internal static AABB OfTwigs(int age, int layers)
    {
        if (IsFull(age))
            return s_full;
        return layers == 0 ? s_bare[age] : s_snowy[age];
    }

    internal static AABB OfSnow(int layers) => s_layers[layers];

    internal static AABB OfAll(int age, int layers)
    {
        AABB twigs = OfTwigs(age, layers);
        return layers == 0
            ? twigs
            : AABB.NewTemp(0.0, 0.0, 0.0, 1.0, Math.Max(twigs.MaxY, s_layers[layers].MaxY), 1.0);
    }

    private static AABB[] MakeLayers()
    {
        var layers = new AABB[BushSnow.MostLayers + 1];
        layers[0] = Block.NullAABB;
        for (int i = 1; i < layers.Length; ++i)
            layers[i] = AABB.NewPermanent(0.0, 0.0, 0.0, 1.0, i / (double)BushSnow.MostLayers, 1.0);
        return layers;
    }
}

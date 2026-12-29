using System;
using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Reactor;

internal sealed class DebrisShape
{
    internal const int TextureCount = 4;
    private const int SideCount = 6;
    private const int Pixels = 16;
    private const double SmallestVolume = 0.125;
    private const double Inset = 0.008;

    private readonly int[] _textures = new int[SideCount];

    internal DebrisShape(int seed)
    {
        var random = new Random(seed);
        AABB box;
        do
            box = Roll(random);
        while ((box.MaxX - box.MinX) * (box.MaxY - box.MinY) * (box.MaxZ - box.MinZ) < SmallestVolume);
        Box = AABB.NewPermanent(Shrink(box.MinX), Shrink(box.MinY), Shrink(box.MinZ), Shrink(box.MaxX),
            Shrink(box.MaxY), Shrink(box.MaxZ));
        for (int i = 0; i < SideCount; ++i)
            _textures[i] = random.NextInt(TextureCount);
    }

    internal AABB Box { get; }

    internal int GetTexture(int side) => _textures[side];

    private static AABB Roll(Random random)
    {
        int x = random.NextInt(Pixels);
        int y = random.NextInt(Pixels);
        int z = random.NextInt(Pixels);
        return AABB.NewPermanent(Scale(x), Scale(y), Scale(z), Scale(x + 1 + random.NextInt(Pixels - x)),
            Scale(y + 1 + random.NextInt(Pixels - y)), Scale(z + 1 + random.NextInt(Pixels - z)));
    }

    private static double Scale(int pixels) => pixels / (double)Pixels;

    private static double Shrink(double edge) => Math.Clamp(edge, Inset, 1.0 - Inset);
}

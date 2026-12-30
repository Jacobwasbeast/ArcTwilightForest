using ConsolesForever.Core;
using ConsolesForever.Util.Math;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Plants;

internal readonly record struct PatchShape(int MinX, int MinZ, int MaxX, int MaxZ)
{
    internal const int VariantCount = 16;

    private const int Size = 16;
    private const int SeedShift = 16;
    private const double Height = 1.0 / Size;

    private static readonly PatchShape[] s_variants = MakeVariants();

    internal static PatchShape At(int x, int y, int z) => s_variants[VariantAt(x, y, z)];

    internal static int VariantAt(int x, int y, int z)
    {
        return (int)(Mth.GetSeed(x, y, z) >> SeedShift) & VariantCount - 1;
    }

    internal static PatchShape FromSeed(long seed)
    {
        return new PatchShape(1 + (int)(seed >> 15 & 3L), 1 + (int)(seed >> 21 & 3L), Size - 1 - (int)(seed >> 12 & 3L),
            Size - 1 - (int)(seed >> 18 & 3L));
    }

    internal PatchShape Join(bool north, bool east, bool south, bool west)
    {
        return new PatchShape(west ? 0 : MinX, north ? 0 : MinZ, east ? Size : MaxX, south ? Size : MaxZ);
    }

    internal AABB ToBox(bool north, bool east, bool south, bool west)
    {
        PatchShape joined = Join(north, east, south, west);
        return AABB.NewTemp(joined.MinX * Height, 0.0, joined.MinZ * Height, joined.MaxX * Height, Height,
            joined.MaxZ * Height);
    }

    private static PatchShape[] MakeVariants()
    {
        var variants = new PatchShape[VariantCount];
        for (int i = 0; i < variants.Length; ++i)
            variants[i] = FromSeed(new Random(i).NextLong());
        return variants;
    }
}

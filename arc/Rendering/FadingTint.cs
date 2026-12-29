using ConsolesForever.Core;

namespace ArcTwilightForest.Rendering;

internal sealed class FadingTint
{
    private const int FoldBit = 256;

    private readonly BlockPos _pace;
    private readonly int _second;

    internal FadingTint(BlockPos pace, int first, int second)
    {
        _pace = pace;
        First = first;
        _second = second;
    }

    internal int First { get; }

    internal int At(BlockPos pos)
    {
        int fade = Fold(pos.X * _pace.X + pos.Y * _pace.Y + pos.Z * _pace.Z);
        return Mix(16, fade) | Mix(8, fade) | Mix(0, fade);
    }

    internal static int Fold(int value)
    {
        int low = value & byte.MaxValue;
        return (value & FoldBit) != 0 ? byte.MaxValue - low : low;
    }

    private int Mix(int shift, int fade)
    {
        int from = First >> shift & byte.MaxValue;
        int to = _second >> shift & byte.MaxValue;
        return (from * (byte.MaxValue - fade) + to * fade) / byte.MaxValue << shift;
    }
}

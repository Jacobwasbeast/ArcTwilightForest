using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.Courtyards;

internal readonly record struct CourtyardCorner(bool IsTop, bool IsLeft, int Rows, int Columns)
{
    internal const int TopRight = 0;
    internal const int BottomRight = 1;
    internal const int BottomLeft = 2;
    internal const int TopLeft = 3;
    internal const int Count = 4;

    private const int LargestClip = 2;

    internal static CourtyardCorner Roll(int index, Random random) => new(index is TopRight or TopLeft,
        index is BottomLeft or TopLeft, random.NextInt(LargestClip) + 1, random.NextInt(LargestClip) + 1);

    internal int FindColumn(int step, int last) => IsLeft ? step : last - step;

    internal int FindRow(int step, int last) => IsTop ? step : last - step;
}

using System;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.FallenTrunks;

internal sealed class TrunkHole
{
    private const int MostTries = 1000;

    private readonly bool[,,] _isOpen;

    internal TrunkHole(TrunkProfile profile, int length, Random random)
    {
        _isOpen = new bool[profile.Width, profile.Width, length];
        int side = profile.SideLength;
        int rows = side + random.NextInt(side);
        int first = 1 + random.NextInt(2 * side - rows);
        int start = 0;
        int width = 0;
        for (int row = first; row < first + rows; ++row)
        {
            if (row == first)
                (start, width) = PickSpan(length, 0, length, random);
            else
                (start, width) = PickBeside(length, start, width, row % side == 0, random);
            (int x, int y) = profile.Unroll(row);
            for (int i = 0; i < width; ++i)
                _isOpen[x, y, FallenTrunk.WornLength + 1 + start + i] = true;
        }
    }

    internal bool Contains(int x, int y, int z) => _isOpen[x, y, z];

    internal bool IsNear(int x, int z)
    {
        for (int y = 0; y < _isOpen.GetLength(1); ++y)
        {
            if (IsOpenAt(x, y, z) || IsOpenAt(x - 1, y, z) || IsOpenAt(x + 1, y, z) || IsOpenAt(x, y, z - 1) ||
                IsOpenAt(x, y, z + 1))
                return true;
        }

        return false;
    }

    private bool IsOpenAt(int x, int y, int z) =>
        x >= 0 && x < _isOpen.GetLength(0) && z >= 0 && z < _isOpen.GetLength(2) && _isOpen[x, y, z];

    private static (int Start, int Width) PickBeside(int length, int start, int width, bool isCorner, Random random)
    {
        (int Start, int Width) span = (start, width);
        for (int i = 0; i < MostTries; ++i)
        {
            span = PickSpan(length, start, start + width - 1, random);
            int end = span.Start + span.Width;
            int shared = Math.Min(end, start + width) - Math.Max(span.Start, start);
            int whole = Math.Max(end, start + width) - Math.Min(span.Start, start);
            if (span.Start != start && (end != start + width || isCorner) && shared * 3 >= whole)
                break;
        }

        return span;
    }

    private static (int Start, int Width) PickSpan(int length, int after, int before, Random random)
    {
        int width = length / 6 + random.NextInt(length / 4 + 2 - length / 6);
        int room = length - 2 * (FallenTrunk.WornLength + 1) - width - 1;
        int lowest = Math.Max(0, after - width);
        return (lowest + random.NextInt(Math.Min(room, before + width) - lowest), width);
    }
}

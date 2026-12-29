using System.Collections.Generic;
using ConsolesForever.Core;

namespace ArcTwilightForest.Building;

public sealed class SpiralCorner : IStringRepresentable
{
    private readonly string _name;
    private readonly bool _isTop;
    private readonly bool _isLeft;

    private SpiralCorner(string name, int index, bool isTop, bool isLeft)
    {
        _name = name;
        Index = index;
        _isTop = isTop;
        _isLeft = isLeft;
    }

    internal static SpiralCorner TopRight { get; } = new("top_right", 0, true, false);
    internal static SpiralCorner BottomRight { get; } = new("bottom_right", 1, false, false);
    internal static SpiralCorner BottomLeft { get; } = new("bottom_left", 2, false, true);
    internal static SpiralCorner TopLeft { get; } = new("top_left", 3, true, true);

    internal static HashSet<SpiralCorner> All { get; } = new() { TopRight, BottomRight, BottomLeft, TopLeft };

    internal int Index { get; }

    internal SpiralCorner FlipSideways() => Of(!_isLeft, _isTop);

    internal SpiralCorner FlipUpright() => Of(_isLeft, !_isTop);

    internal static SpiralCorner At(int index)
    {
        foreach (SpiralCorner corner in All)
        {
            if (corner.Index == index)
                return corner;
        }

        return TopRight;
    }

    internal static SpiralCorner Of(bool isLeft, bool isTop)
    {
        if (isLeft)
            return isTop ? TopLeft : BottomLeft;
        return isTop ? TopRight : BottomRight;
    }

    public string GetSerializedName() => _name;

    public override string ToString() => _name;
}

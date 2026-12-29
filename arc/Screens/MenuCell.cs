using System;
using ConsolesForever.Client.Gui.Scenes.Containers;

namespace ArcTwilightForest.Screens;

internal readonly struct MenuCell
{
    private const float Overlap = 4.0f;
    private const float SideCost = 2.0f;
    private const float CentreCost = 0.01f;

    private readonly float _x0;
    private readonly float _y0;
    private readonly float _x1;
    private readonly float _y1;

    internal MenuCell(SectionLayout layout, int index)
    {
        _x0 = layout.X + (layout.SlotList ? index % layout.Columns * layout.Pitch : 0.0f);
        _y0 = layout.Y + (layout.SlotList ? index / layout.Columns * layout.Pitch : 0.0f);
        _x1 = _x0 + (layout.SlotList ? layout.Pitch : layout.Width);
        _y1 = _y0 + (layout.SlotList ? layout.Pitch : layout.Height);
    }

    internal bool Reaches(MenuCell other, TapState direction, out float cost)
    {
        float ahead = direction switch
        {
            TapState.Up => _y0 - other._y1,
            TapState.Down => other._y0 - _y1,
            TapState.Left => _x0 - other._x1,
            _ => other._x0 - _x1
        };
        bool isVertical = direction is TapState.Up or TapState.Down;
        float side = isVertical ? GetGap(_x0, _x1, other._x0, other._x1) : GetGap(_y0, _y1, other._y0, other._y1);
        float shift = isVertical ? _x0 + _x1 - other._x0 - other._x1 : _y0 + _y1 - other._y0 - other._y1;
        cost = ahead + side * SideCost + MathF.Abs(shift) * CentreCost;
        return ahead > -Overlap && (isVertical || side == 0.0f);
    }

    private static float GetGap(float start, float end, float otherStart, float otherEnd) =>
        MathF.Max(MathF.Max(start - otherEnd, otherStart - end), 0.0f);
}

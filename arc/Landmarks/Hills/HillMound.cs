using ArcTwilightForest.Landmarks.Shaping;
using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.Hills;

internal sealed class HillMound : HollowMound
{
    private const int MoundRise = 10;
    private const double RimWidth = 2.0;
    private const double Bowl = 0.1;

    private readonly int _floorRise;

    internal HillMound(BoundingBox box, int size) : base(box, size, MoundRise) => _floorRise = size + size / 2;

    protected override double GetFloor(double distance, int y) =>
        Hill(distance, y - Foot - _floorRise - 0.5, RimWidth - Inner, Bowl);
}

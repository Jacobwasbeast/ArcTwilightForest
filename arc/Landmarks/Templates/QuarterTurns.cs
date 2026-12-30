using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.Templates;

internal static class QuarterTurns
{
    private const int Mask = 3;

    internal static Rotation Between(Direction from, Direction to) =>
        Rotation.Values[to.Data2D - from.Data2D & Mask];
}

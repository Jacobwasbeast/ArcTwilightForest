using System;

namespace ArcTwilightForest.Landmarks.Labyrinths;

internal sealed class RoomKind
{
    internal Action<PieceCanvas> Decorate { get; init; }
    internal bool HasFloor { get; init; } = true;
    internal bool HasGates { get; init; } = true;
    internal bool IsSealed { get; init; }
    internal bool IsStraight { get; init; }
    internal int SpawnList { get; init; }
}

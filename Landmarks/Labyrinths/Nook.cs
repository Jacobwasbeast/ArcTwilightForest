using System;

namespace ArcTwilightForest.Landmarks.Labyrinths;

internal sealed record Nook(Action<PieceCanvas> Decorate, int SpawnList = 0);

using System;

namespace ArcTwilightForest.Landmarks.AuroraPalaces;

internal sealed record PalaceFloorKind(int Weight, FloorParts Entry, FloorParts Exit, Action<PalaceRoom> Build);

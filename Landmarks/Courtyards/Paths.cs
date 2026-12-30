using System;

namespace ArcTwilightForest.Landmarks.Courtyards;

[Flags]
internal enum Paths
{
    None = 0,
    East = 1,
    South = 2,
    West = 4,
    North = 8,
    All = East | South | West | North,
    Taken = 16
}

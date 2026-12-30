using System;

namespace ArcTwilightForest.Landmarks.Strongholds;

[Flags]
internal enum RuinExits : byte
{
    None = 0,
    Ahead = 1,
    Left = 2,
    Right = 4
}

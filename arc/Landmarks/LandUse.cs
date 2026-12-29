using System;

namespace ArcTwilightForest.Landmarks;

[Flags]
internal enum LandUse : byte
{
    None = 0,
    Surface = 1,
    Underground = 2,
    Plants = 4
}

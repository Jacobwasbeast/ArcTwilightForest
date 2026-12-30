using System;

namespace ArcTwilightForest.Landmarks.AuroraPalaces;

[Flags]
internal enum FloorParts
{
    None = 0,
    LeftFront = 1,
    Front = 2,
    RightFront = 4,
    Right = 8,
    RightBack = 16,
    Back = 32,
    LeftBack = 64,
    Left = 128,
    Middle = 256,
    Pillars = 512
}

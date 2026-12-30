using System;

namespace ArcTwilightForest.Mobs.Bosses.DarkTower;

[Flags]
internal enum GhastMood : byte
{
    None = 0,
    Watching = 1,
    Charging = 2,
    Tantrum = 4
}

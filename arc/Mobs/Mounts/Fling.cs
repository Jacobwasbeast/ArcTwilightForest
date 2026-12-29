using ArcTwilightForest.Geometry;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Mobs.Mounts;

internal sealed class Fling
{
    internal Fling(LivingEntity thrower, Vector3d push, long time)
    {
        Thrower = thrower;
        Push = push;
        Time = time;
    }

    internal LivingEntity Thrower { get; set; }
    internal bool HasLaunched { get; set; }
    internal Vector3d Push { get; }
    internal long Time { get; }
}

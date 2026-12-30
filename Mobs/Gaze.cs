using System;
using ArcTwilightForest.Geometry;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Mobs;

internal static class Gaze
{
    private const double Farthest = 128.0;

    internal static bool IsOn(LivingEntity watcher, Entity watched, double tolerance)
    {
        double eyes = watched.GetEyeHeight();
        return IsOn(watcher, watched, eyes, tolerance) || IsOn(watcher, watched, 0.5, tolerance) ||
               IsOn(watcher, watched, eyes * 0.5, tolerance);
    }

    internal static bool IsMeeting(LivingEntity watcher, Entity watched, double tolerance) =>
        IsOn(watcher, watched, watched.GetEyeHeight(), tolerance / Math.Sqrt(watcher.DistanceToSqr(watched)));

    private static bool IsOn(LivingEntity watcher, Entity watched, double height, double tolerance)
    {
        double eyes = watcher.Y + watcher.GetEyeHeight();
        var line = new Vector3d(watched.X - watcher.X, watched.Y + height - eyes, watched.Z - watcher.Z);
        double length = line.Length;
        Vec3 look = watcher.GetViewVector(1.0f);
        double match = (look.X * line.X + look.Y * line.Y + look.Z * line.Z) / length;
        return match > 1.0 - tolerance && length <= Farthest &&
               watcher.Level.Clip(Vec3.NewTemp(watched.X, watched.Y + height, watched.Z),
                   Vec3.NewTemp(watcher.X, eyes, watcher.Z)) == null;
    }
}

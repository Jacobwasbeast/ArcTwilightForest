using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Decoration;

namespace ArcTwilightForest.Scepters;

internal static class SightLine
{
    private const double Range = 20.0;

    internal static LivingEntity Find(LivingEntity viewer)
    {
        Vec3 eye = viewer.GetEyePosition(1.0f);
        Vec3 look = viewer.GetViewVector(1.0f);
        var end = new Vec3(eye.X + look.X * Range, eye.Y + look.Y * Range, eye.Z + look.Z * Range);
        AABB path = viewer.BoundingBox.Expand(look.X * Range, look.Y * Range, look.Z * Range).Grow(1.0);
        Entity nearest = null;
        double best = double.MaxValue;
        foreach (Entity candidate in viewer.Level.GetEntities(viewer, path, null))
        {
            if (!candidate.IsPickable())
                continue;
            AABB box = candidate.BoundingBox.Grow(candidate.GetPickRadius());
            double distance = box.Contains(eye) ? 0.0 : box.Clip(eye, end)?.Location.DistanceTo(eye) ?? best;
            if (distance >= best)
                continue;
            best = distance;
            nearest = candidate;
        }

        return nearest as LivingEntity is { } living and not ArmorStand ? living : null;
    }
}

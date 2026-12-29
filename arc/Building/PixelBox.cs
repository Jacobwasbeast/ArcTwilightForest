using ConsolesForever.Core;

namespace ArcTwilightForest.Building;

internal static class PixelBox
{
    private const double Size = 16.0;

    internal static AABB Make(double minX, double minY, double minZ, double maxX, double maxY, double maxZ)
    {
        return AABB.NewPermanent(minX / Size, minY / Size, minZ / Size, maxX / Size, maxY / Size, maxZ / Size);
    }

    internal static AABB Turn(AABB north, Direction facing)
    {
        return facing.Data3D switch
        {
            (int)DirectionId.South => AABB.NewPermanent(1.0 - north.MaxX, north.MinY, 1.0 - north.MaxZ,
                1.0 - north.MinX, north.MaxY, 1.0 - north.MinZ),
            (int)DirectionId.West => AABB.NewPermanent(north.MinZ, north.MinY, 1.0 - north.MaxX, north.MaxZ,
                north.MaxY, 1.0 - north.MinX),
            (int)DirectionId.East => AABB.NewPermanent(1.0 - north.MaxZ, north.MinY, north.MinX, 1.0 - north.MinZ,
                north.MaxY, north.MaxX),
            _ => north
        };
    }
}

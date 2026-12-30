using System;
using ArcTwilightForest.Terrain.Decoration;
using ArcTwilightForest.Trees;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Terrain.Features;

internal static class MushroomCaps
{
    internal static void Place(Level level, BlockPos center, int height, int radius, BlockState cap, MushroomCap shape)
    {
        switch (shape)
        {
            case MushroomCap.Classic:
                PlaceClassic(level, center, height, radius, cap);
                break;
            case MushroomCap.Smooth:
                PlaceSmooth(level, center, height, radius, cap);
                break;
            case MushroomCap.Round:
                PlaceRound(level, center, height, radius, cap);
                break;
            default:
                PlaceFlat(level, center, height, radius, cap);
                break;
        }
    }

    internal static BlockState Face(BlockState cap, bool up, bool west, bool east, bool north, bool south)
    {
        cap = HugeMushroomBlock.WithFace(cap, Direction.Down, false);
        cap = HugeMushroomBlock.WithFace(cap, Direction.UP, up);
        cap = HugeMushroomBlock.WithFace(cap, Direction.West, west);
        cap = HugeMushroomBlock.WithFace(cap, Direction.East, east);
        cap = HugeMushroomBlock.WithFace(cap, Direction.North, north);
        return HugeMushroomBlock.WithFace(cap, Direction.South, south);
    }

    internal static void Set(Level level, BlockPos pos, BlockState state)
    {
        BlockState old = level.GetBlockState(pos);
        if (TreeSpace.IsGroundOrFlower(old) && !old.IsSolidRender())
            ForestEdits.Set(level, pos, state);
    }

    private static void PlaceFlat(Level level, BlockPos center, int height, int radius, BlockState cap)
    {
        for (int x = -radius; x <= radius; ++x)
        {
            for (int z = -radius; z <= radius; ++z)
            {
                bool isEdgeX = Math.Abs(x) == radius;
                bool isEdgeZ = Math.Abs(z) == radius;
                if (isEdgeX && isEdgeZ)
                    continue;
                Set(level, center.Offset(x, height, z), Face(cap, true, x == -radius || isEdgeZ && x == 1 - radius,
                    x == radius || isEdgeZ && x == radius - 1, z == -radius || isEdgeX && z == 1 - radius,
                    z == radius || isEdgeX && z == radius - 1));
            }
        }
    }

    private static void PlaceClassic(Level level, BlockPos center, int height, int radius, BlockState cap)
    {
        int inner = radius - 2;
        for (int y = height - 3; y <= height; ++y)
        {
            int reach = y < height ? radius : radius - 1;
            for (int x = -reach; x <= reach; ++x)
            {
                for (int z = -reach; z <= reach; ++z)
                {
                    if (y >= height || Math.Abs(x) == reach != (Math.Abs(z) == reach))
                        Set(level, center.Offset(x, y, z),
                            Face(cap, y >= height - 1, x < -inner, x > inner, z < -inner, z > inner));
                }
            }
        }
    }

    private static void PlaceSmooth(Level level, BlockPos center, int height, int radius, BlockState cap)
    {
        for (int row = 0; row <= 3; ++row)
        {
            int reach = radius - Math.Max(0, row - 1) + 1;
            int above = row > 0 ? reach - 1 : reach;
            for (int x = -reach; x <= reach; ++x)
            {
                for (int z = -reach; z <= reach; ++z)
                {
                    if (IsInSmooth(row, reach, x, z))
                        Set(level, center.Offset(x, height - 2 + row, z), Face(cap, !IsInSmooth(row + 1, above, x, z),
                            x < 0 && !IsInSmooth(row, reach, x - 1, z), x > 0 && !IsInSmooth(row, reach, x + 1, z),
                            z < 0 && !IsInSmooth(row, reach, x, z - 1), z > 0 && !IsInSmooth(row, reach, x, z + 1)));
                }
            }
        }
    }

    private static bool IsInSmooth(int row, int reach, int x, int z)
    {
        x = Math.Abs(x);
        z = Math.Abs(z);
        if (row > 3 || x > reach || z > reach)
            return false;
        if (row >= 2)
            return true;
        bool isEdgeX = x == reach;
        bool isEdgeZ = z == reach;
        if (row == 1 && (isEdgeX && z == reach - 1 || isEdgeZ && x == reach - 1))
            return false;
        return isEdgeX != isEdgeZ || x == z && x == reach - 1;
    }

    private static void PlaceRound(Level level, BlockPos center, int height, int radius, BlockState cap)
    {
        for (int y = height - 2; y <= height; ++y)
        {
            int reach = y == height - 1 ? radius + 2 : radius + 1;
            double limit = reach + 0.1;
            for (int x = -reach; x <= reach; ++x)
            {
                for (int z = -reach; z <= reach; ++z)
                {
                    double distance = Math.Sqrt(x * x + z * z);
                    if (distance > limit)
                        continue;
                    bool isTop = y > height - 2 && (y == height || distance > limit - 1.0);
                    Set(level, center.Offset(x, y, z), Face(cap, isTop, IsOutside(x - 1, z, limit),
                        IsOutside(x + 1, z, limit), IsOutside(x, z - 1, limit), IsOutside(x, z + 1, limit)));
                }
            }
        }
    }

    private static bool IsOutside(int x, int z, double limit) => Math.Sqrt(x * x + z * z) > limit;
}

using System;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs;

internal sealed class HomeArea
{
    private const string Key = "HomePos";
    private const string DimensionTag = "Dimension";

    private readonly int _radius;
    private readonly int _lowest;
    private readonly int _highest;
    private readonly int _boxHeight;
    private int _dimension;

    internal HomeArea(int radius) : this(radius, int.MinValue, int.MaxValue)
    {
    }

    internal HomeArea(int radius, int lowest, int highest)
    {
        _radius = radius;
        _lowest = lowest;
        _highest = highest;
    }

    private HomeArea(int reach, int boxHeight) : this(reach, int.MinValue, int.MaxValue) => _boxHeight = boxHeight;

    internal BlockPos? Center { get; private set; }

    internal static HomeArea Box(int reach, int height) => new(reach, height);

    internal void Set(Level level, BlockPos center)
    {
        Center = center;
        _dimension = level.Dimension.GetDimensionType().Id;
    }

    internal bool Contains(Entity entity) => Contains(entity.Level, entity.X, entity.Y, entity.Z);

    internal bool Contains(Level level, double x, double y, double z)
    {
        if (Center is not { } center || !IsIn(level))
            return true;
        return _boxHeight > 0
            ? Math.Abs(center.X - Mth.Floor(x)) <= _radius && Math.Abs(center.Z - Mth.Floor(z)) <= _radius &&
              Math.Abs(center.Y - Mth.Floor(y)) <= _boxHeight
            : y > _lowest && y < _highest && center.DistSqr(x, y, z) < _radius * _radius;
    }

    internal bool IsIn(Level level) =>
        Center != null && level.Dimension.GetDimensionType().Id == _dimension;

    internal void Save(CompoundTag tag)
    {
        if (Center is not { } center)
            return;
        CompoundTag home = NbtUtils.WriteBlockPos(center);
        home.PutInt(DimensionTag, _dimension);
        tag.Put(Key, home);
    }

    internal void Load(CompoundTag tag)
    {
        if (!tag.Contains(Key))
            return;
        CompoundTag home = tag.GetCompound(Key);
        Center = NbtUtils.ReadBlockPos(home);
        _dimension = home.GetInt(DimensionTag);
    }
}

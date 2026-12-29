using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcTwilightForest.Mobs;

internal sealed class HomeArea
{
    private const string Key = "HomePos";
    private const string DimensionTag = "Dimension";

    private readonly int _radius;
    private readonly int _lowest;
    private readonly int _highest;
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

    internal BlockPos? Center { get; private set; }

    internal void Set(Level level, BlockPos center)
    {
        Center = center;
        _dimension = level.Dimension.GetDimensionType().Id;
    }

    internal bool Contains(Entity entity)
    {
        return Center is not { } center || entity.Level.Dimension.GetDimensionType().Id != _dimension ||
               (entity.Y > _lowest && entity.Y < _highest &&
                center.DistSqr(entity.X, entity.Y, entity.Z) < _radius * _radius);
    }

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

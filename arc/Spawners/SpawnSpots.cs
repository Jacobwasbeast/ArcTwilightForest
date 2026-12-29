using System;
using System.Collections.Generic;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Spawners;

internal sealed class SpawnSpots
{
    private readonly List<BlockPos> _found = new();
    private BlockPos? _scan;
    private int _wanted;

    internal IReadOnlyList<BlockPos> Found => _found;

    internal void Clear() => _found.Clear();

    internal void Restart(BlockPos spawner) => _scan = spawner;

    internal void Scan(Level level, BlockPos spawner, int range, int most)
    {
        if (_wanted < 1)
            _wanted = level.Random.NextInt(1 + Math.Max(0, most));
        if (_found.Count >= _wanted)
            return;
        BlockPos spot = _scan is { } last && IsWithin(spawner, last, range) ? last : FindStart(level, spawner);
        BlockState floor = level.GetBlockState(spot.Below());
        if (floor.GetMaterial() == Material.Air)
        {
            _scan = spot.Below();
            return;
        }

        if (IsFloor(floor) && level.Random.NextBoolean() && !_found.Contains(spot) && level.IsEmptyBlock(spot))
            _found.Add(spot);
        BlockPos next = spot.Relative(Direction.From2DDataValue(level.Random.NextInt(4)));
        _scan = level.GetBlockState(next).GetMaterial().IsSolid() ? null : next;
    }

    private static bool IsFloor(BlockState state) =>
        state.GetMaterial().IsSolid() || state.GetBlock() == TwilightRegistry.FindBlock("coronation_carpet");

    private static BlockPos FindStart(Level level, BlockPos spawner)
    {
        BlockPos below = spawner.Below();
        return level.IsEmptyBlock(below) ? below : spawner.Above();
    }

    private static bool IsWithin(BlockPos center, BlockPos pos, int range) =>
        Math.Abs(pos.X - center.X) <= range && Math.Abs(pos.Y - center.Y) <= range &&
        Math.Abs(pos.Z - center.Z) <= range;
}

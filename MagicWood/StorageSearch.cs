using System;
using System.Collections.Generic;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Selectors;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Chunks;
using ConsolesForever.Menus.Containers;

namespace ArcTwilightForest.MagicWood;

internal sealed class StorageSearch
{
    private const int InputRange = 2;
    private const double Rise = 1.9;
    private const double EntityRise = 0.9;

    private readonly Level _level;
    private readonly BlockPos _core;
    private readonly int _range;

    internal StorageSearch(Level level, BlockPos core, int range)
    {
        _level = level;
        _core = core;
        _range = range;
    }

    internal List<Storage> Inputs { get; } = new();
    internal List<Storage> Outputs { get; } = new();

    internal void Run()
    {
        for (int x = (_core.X - _range) >> 4; x <= (_core.X + _range) >> 4; ++x)
        {
            for (int z = (_core.Z - _range) >> 4; z <= (_core.Z + _range) >> 4; ++z)
            {
                LevelChunk chunk = _level.GetChunkIfHasChunk(x, z, false);
                if (chunk != null)
                    SearchChunk(chunk);
            }
        }

        SearchEntities();
    }

    private void SearchChunk(LevelChunk chunk)
    {
        foreach (KeyValuePair<BlockPos, BlockEntity> entry in chunk.BlockEntityMap)
        {
            BlockPos pos = entry.Key;
            if (entry.Value.IsRemoved() || entry.Value is not IContainer container || !IsWithin(pos, _range))
                continue;
            if (container is ChestBlockEntity && _level.GetBlock(pos) is ChestBlock chest)
                container = chest.GetContainer(_level, pos, true);
            if (container != null)
                Add(container, IsWithin(pos, InputRange), pos.X + 0.5, pos.Y + Rise, pos.Z + 0.5);
        }
    }

    private void SearchEntities()
    {
        AABB near = AABB.NewTemp(_core).Grow(_range);
        foreach (Entity entity in _level.GetEntities(null, near, EntitySelector.ContainerEntitySelector, null))
        {
            bool isInput = entity.BoundingBox.Intersects(AABB.NewTemp(_core).Grow(InputRange));
            Add((IContainer)entity, isInput, entity.X, entity.Y + entity.BbHeight + EntityRise, entity.Z);
        }
    }

    private void Add(IContainer container, bool isInput, double x, double y, double z)
    {
        List<Storage> found = isInput ? Inputs : Outputs;
        found.Add(new Storage(container, x, y, z));
    }

    private bool IsWithin(BlockPos pos, int range)
    {
        return pos != _core && Math.Abs(pos.X - _core.X) <= range && Math.Abs(pos.Y - _core.Y) <= range &&
               Math.Abs(pos.Z - _core.Z) <= range;
    }
}

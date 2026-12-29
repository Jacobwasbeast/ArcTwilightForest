using System.Collections.Generic;
using Arc.Api.Saving;
using Arc.Api.World;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Chunks;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Levels;

namespace ArcTwilightForest.Terrain.Decoration;

public sealed class SpilledBlocks : VersionedSavedData
{
    private const string Name = "twilightforest_spilled_blocks";
    private const byte CompoundType = 10;

    private readonly object _lock = new();
    private readonly Dictionary<ChunkPos, Dictionary<BlockPos, BlockState>> _chunks = new();

    private SpilledBlocks(string id) : base(id)
    {
    }

    protected override int Version => 1;

    internal static SpilledBlocks Get(Level level)
    {
        return PersistentStateManager.GetOrCreate((ServerLevel)level, Name, id => new SpilledBlocks(id));
    }

    internal void Add(BlockPos pos, BlockState state)
    {
        var chunk = new ChunkPos(pos.X >> 4, pos.Z >> 4);
        lock (_lock)
        {
            if (!_chunks.TryGetValue(chunk, out Dictionary<BlockPos, BlockState> blocks))
                _chunks[chunk] = blocks = new Dictionary<BlockPos, BlockState>();
            blocks[pos] = state;
        }

        SetDirty();
    }

    internal bool Take(int chunkX, int chunkZ, out Dictionary<BlockPos, BlockState> blocks)
    {
        lock (_lock)
        {
            if (!_chunks.Remove(new ChunkPos(chunkX, chunkZ), out blocks))
                return false;
        }

        SetDirty();
        return true;
    }

    protected override void Read(CompoundTag tag)
    {
        var states = new List<BlockState>();
        ListTag palette = tag.GetList("palette", CompoundType);
        for (int i = 0; i < palette.Size(); ++i)
            states.Add(NbtUtils.ReadBlockState(palette.GetCompound(i)));
        int[] blocks = tag.GetIntArray("blocks");
        for (int i = 0; i + 3 < blocks.Length; i += 4)
            Add(new BlockPos(blocks[i], blocks[i + 1], blocks[i + 2]), states[blocks[i + 3]]);
    }

    protected override void Write(CompoundTag tag)
    {
        var palette = new ListTag();
        var indices = new Dictionary<BlockState, int>();
        var saved = new List<int>();
        lock (_lock)
        {
            foreach (Dictionary<BlockPos, BlockState> blocks in _chunks.Values)
            {
                foreach (KeyValuePair<BlockPos, BlockState> block in blocks)
                {
                    if (!indices.TryGetValue(block.Value, out int index))
                    {
                        index = indices.Count;
                        indices[block.Value] = index;
                        palette.Add(NbtUtils.WriteBlockState(block.Value));
                    }

                    saved.Add(block.Key.X);
                    saved.Add(block.Key.Y);
                    saved.Add(block.Key.Z);
                    saved.Add(index);
                }
            }
        }

        tag.Put("palette", palette);
        tag.PutIntArray("blocks", saved.ToArray());
    }
}

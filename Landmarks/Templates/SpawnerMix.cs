using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcTwilightForest.Landmarks.Templates;

internal sealed class SpawnerMix : BlockChange
{
    private const string EntityTag = "SpawnData";
    private const string TypeTag = "id";
    private const string RangeTag = "SpawnRange";
    private const string DelayTag = "Delay";
    private const string ShortestDelayTag = "MinSpawnDelay";
    private const float DelayShare = 0.25f;

    private readonly short _range;
    private readonly ulong[] _mobs;

    internal SpawnerMix(short range, params ulong[] mobs)
    {
        _range = range;
        _mobs = mobs;
    }

    internal override BlockState Change(Level level, BlockPos pos, BlockState state) => state;

    internal override void Adjust(BlockPos pos, CompoundTag data)
    {
        if (!data.Contains(ShortestDelayTag))
            return;
        data.PutShort(RangeTag, _range);
        data.PutShort(DelayTag, (short)(data.GetShort(ShortestDelayTag) * DelayShare));
        if (data.Contains(EntityTag))
            return;
        var mob = new CompoundTag();
        mob.PutString(TypeTag, EntityIO.GetKey(_mobs[MakeRandom(pos, 1).NextInt(_mobs.Length)]).ToString());
        data.Put(EntityTag, mob);
    }
}

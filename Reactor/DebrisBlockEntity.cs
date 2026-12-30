using Arc.Api.BlockEntities;
using Arc.Api.Util;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Blocks;
using ConsolesForever.Nbt;

namespace ArcTwilightForest.Reactor;

public sealed class DebrisBlockEntity : BlockEntity, ITickable, IBlockEntityClientSerializable
{
    private const string SeedKey = "seed";
    private const string AgeKey = "timeAlive";
    private const string RerollsKey = "rerolls";
    private const string DisappearsKey = "will_disappear";
    private const int RerollAge = 5;
    private const int RerollChance = 5;
    private const int LastAge = 60;

    private DebrisShape _shape;
    private int _seed;
    private int _age;
    private bool _rerolls;
    private bool _disappears = true;

    internal DebrisShape Shape => _shape ??= new DebrisShape(_seed);

    public override ulong GetType() => TwilightReactor.DebrisType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new DebrisBlockEntity
        {
            _seed = _seed,
            _age = _age,
            _rerolls = _rerolls,
            _disappears = _disappears
        };
        Clone(copy);
        return copy;
    }

    public override void Tick()
    {
        if (Level.IsClientSide)
            return;
        if (_disappears && ++_age >= LastAge)
        {
            Level.DestroyBlock(Pos, false);
            return;
        }

        if (_seed == 0 || _disappears && _age == RerollAge || _rerolls && Level.Random.NextInt(RerollChance) == 0)
            Reroll();
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        FromClientTag(tag);
        _age = tag.GetInt(AgeKey);
        _rerolls = tag.GetBoolean(RerollsKey);
        _disappears = !tag.Contains(DisappearsKey) || tag.GetBoolean(DisappearsKey);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        ToClientTag(tag);
        tag.PutInt(AgeKey, _age);
        tag.PutBoolean(RerollsKey, _rerolls);
        tag.PutBoolean(DisappearsKey, _disappears);
        return base.Save(tag);
    }

    public void FromClientTag(CompoundTag tag)
    {
        _seed = tag.GetInt(SeedKey);
        _shape = null;
        if (Level is not { IsClientSide: true })
            return;
        BlockState state = Level.GetBlockState(Pos);
        Level.SendBlockUpdated(Pos, state, state, Block.UpdateClients, false);
    }

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        tag.PutInt(SeedKey, _seed);
        return tag;
    }

    private void Reroll()
    {
        _seed = Level.Random.NextInt(int.MaxValue - 1) + 1;
        _shape = null;
        SetChanged();
        this.Sync();
    }
}

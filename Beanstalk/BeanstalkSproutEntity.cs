using Arc.Api.Util;
using ArcTwilightForest.Building;
using ArcTwilightForest.Clouds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Nbt;
using ConsolesForever.Util.Math;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Math = System.Math;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Beanstalk;

public sealed class BeanstalkSproutEntity : BlockEntity, ITickable
{
    internal const int RumbleTicks = 100;
    private const int LeastHeight = 100;
    private const int CloudHeight = 207;
    private const int HighestTop = 250;
    private const int MostBlocked = 15;
    private const int DustCount = 20;
    private const int DustReach = 5;
    private const int CloudGap = 7;
    private const float Thickness = 2.5f;
    private const int TipLayers = 5;

    private int _ticks;
    private int _layer;
    private int _blocked;
    private int _nextLeaves;
    private int _shift;
    private int _top;
    private float _spin;
    private float _wave;

    public override ulong GetType() => TwilightBeanstalk.SproutType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new BeanstalkSproutEntity();
        copy.Load(Save(new CompoundTag()));
        Clone(copy);
        return copy;
    }

    public override void Tick()
    {
        if (++_ticks == 1)
            Plan(Level.Random);
        if (Level.IsClientSide)
        {
            if (_ticks < RumbleTicks)
                Shake();
        }
        else if (_ticks > RumbleTicks && _ticks % 2 == 0)
        {
            Grow();
        }
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        _ticks = tag.GetInt("ticker");
        _layer = tag.GetInt("layer");
        _blocked = tag.GetInt("blocksSkipped");
        _nextLeaves = tag.GetInt("nextLeafY");
        _shift = tag.GetInt("yOffset");
        _top = tag.GetInt("maxY");
        _spin = tag.GetFloat("cScale");
        _wave = tag.GetFloat("rScale");
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        tag.PutInt("ticker", _ticks);
        tag.PutInt("layer", _layer);
        tag.PutInt("blocksSkipped", _blocked);
        tag.PutInt("nextLeafY", _nextLeaves);
        tag.PutInt("yOffset", _shift);
        tag.PutInt("maxY", _top);
        tag.PutFloat("cScale", _spin);
        tag.PutFloat("rScale", _wave);
        return base.Save(tag);
    }

    private void Plan(Random random)
    {
        _nextLeaves = Pos.Y + 10 + random.NextInt(10);
        _shift = random.NextInt(100);
        _spin = random.NextFloat() * 0.25f + 0.125f;
        _wave = random.NextFloat() * 0.25f + 0.125f;
        _top = Math.Min(Math.Max(Pos.Y + LeastHeight, CloudHeight), HighestTop);
    }

    private void Shake()
    {
        Random random = Level.Random;
        for (int i = 0; i < DustCount; ++i)
        {
            float x = Pos.X + random.NextFloat() + random.NextInt(DustReach * 2 - 1) - DustReach + 1;
            float z = Pos.Z + random.NextFloat() + random.NextInt(DustReach * 2 - 1) - DustReach + 1;
            BlockState ground = Level.GetBlockState(new BlockPos(Mth.Floor(x), Pos.Y - 1, Mth.Floor(z)));
            if (ground.GetMaterial().IsSolid())
                Level.AddParticle(ParticleType.ParticleBlockCrack, x, Pos.Y, z, 0.0, 0.0, 0.0,
                    new[] { Block.GetStateId(ground) });
        }
    }

    private void Grow()
    {
        int y = Pos.Y + _layer;
        if (_blocked >= MostBlocked || y >= _top)
        {
            Level.SetBlockAndUpdate(Pos, TwilightMasonry.HugeStalk.DefaultBlockState);
            return;
        }

        float baseRadius = 4.0f + Mth.Sin((Pos.Y + _shift) * _wave) * 3.0f;
        float x = Pos.X - Mth.Sin((Pos.Y + _shift) * _spin) * baseRadius;
        float z = Pos.Z - Mth.Cos((Pos.Y + _shift) * _spin) * baseRadius;
        float radius = 5.0f + Mth.Sin((y + _shift) * _wave) * 2.5f;
        float turn = (y + _shift) * _spin;
        GrowLayer(x + Mth.Sin(turn) * radius, y, z + Mth.Cos(turn) * radius);
        if (y == _nextLeaves)
        {
            bool isEven = y % 2 == 0;
            float reach = radius + (isEven ? Thickness : -Thickness);
            BeanstalkLeaves.Place(Level,
                new BlockPos((int)(x + Mth.Sin(turn) * reach), y, (int)(z + Mth.Cos(turn) * reach)));
            _nextLeaves = y + 5 + Level.Random.NextInt(10);
            if (_nextLeaves % 2 == 0 == isEven)
                ++_nextLeaves;
        }

        ++_layer;
    }

    private void GrowLayer(float centerX, int y, float centerZ)
    {
        float thickness = _top - y < TipLayers ? Thickness * (_top - y) / TipLayers : Thickness;
        int reach = Mth.Ceil(thickness);
        _blocked = 0;
        for (int x = Mth.Floor(centerX) - reach; x <= Mth.Ceil(centerX) + reach && _blocked < MostBlocked; ++x)
        {
            for (int z = Mth.Floor(centerZ) - reach; z <= Mth.Ceil(centerZ) + reach && _blocked < MostBlocked; ++z)
            {
                float distance = (x - centerX) * (x - centerX) + (z - centerZ) * (z - centerZ);
                if (distance >= thickness * thickness)
                    continue;
                if (!PlaceStalk(new BlockPos(x, y, z)))
                    ++_blocked;
                if (distance < thickness)
                    PlaceStalk(new BlockPos(x, y + 1, z));
                if (distance < thickness / 2.0f)
                    PlaceStalk(new BlockPos(x, y + 2, z));
            }
        }
    }

    private bool PlaceStalk(BlockPos pos)
    {
        BlockState state = Level.GetBlockState(pos);
        Block block = state.GetBlock();
        if (block == TwilightMasonry.HugeStalk || block == TwilightBeanstalk.Sprout)
            return true;
        if (!block.MayReplaceWithPlace(Level, pos) && state.GetMaterial() != Material.Leaves && !IsCloud(block))
            return false;
        Level.SetBlockAndUpdate(pos, TwilightMasonry.HugeStalk.DefaultBlockState);
        for (int i = 1; i < CloudGap; ++i)
        {
            if (IsCloud(Level.GetBlock(pos.Above(i))))
                Level.SetBlockAndUpdate(pos.Above(i), GameBlocks.Air.DefaultBlockState);
        }

        return true;
    }

    private static bool IsCloud(Block block) => block == TwilightClouds.Fluffy || block == TwilightClouds.Wispy;
}

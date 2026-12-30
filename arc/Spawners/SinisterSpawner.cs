using Arc.Api.BlockEntities;
using System;
using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Storage;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Levels;

namespace ArcTwilightForest.Spawners;

internal sealed class SinisterSpawner : BaseMobSpawner
{
    private const string SparksTag = "ParticleOptions";
    private const string CrowdRangeTag = "EntityScanRange";
    private const string PotentialsTag = "SpawnPotentials";
    private const int ResetEvent = 1;
    private const int Burst = 10;
    private const float FullTurn = 360.0f;
    private const double SpinSpeed = 1000.0;
    private const double SpinRest = 200.0;

    private readonly SinisterSpawnerEntity _owner;
    private readonly SpawnSpots _spots = new();
    private readonly List<ParticleType> _sparks = new();
    private int _crowdRange;

    internal SinisterSpawner(SinisterSpawnerEntity owner)
    {
        _owner = owner;
        _crowdRange = SpawnRange;
    }

    public override Level GetLevel() => _owner.Level;

    public override BlockPos GetPos() => _owner.Pos;

    public override void BroadcastEvent(int @event) =>
        _owner.Level.BlockEvent(_owner.Pos, TwilightSpawners.Sinister, @event, 0);

    public override void SetNextSpawnData(SpawnData data)
    {
        base.SetNextSpawnData(data);
        if (GetLevel() is { IsClientSide: false })
            _owner.Sync();
    }

    public override int OnEventTriggered(int @event) => @event == ResetEvent ? base.OnEventTriggered(@event) : 0;

    public override void Tick()
    {
        if (!IsNearPlayer())
            MoSpin = Spin;
        else if (GetLevel().IsClientSide)
            Smoulder();
        else
            Work();
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        SpawnerSparks.Load(tag, SparksTag, _sparks);
        _crowdRange = tag.Contains(CrowdRangeTag) ? tag.GetInt(CrowdRangeTag) : SpawnRange;
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        SpawnerSparks.Save(tag, SparksTag, _sparks);
        tag.PutInt(CrowdRangeTag, _crowdRange);
        return tag;
    }

    internal CompoundTag SaveForClient(CompoundTag tag)
    {
        Save(tag);
        tag.Remove(PotentialsTag);
        return tag;
    }

    internal void SetSparks(ParticleType[] sparks)
    {
        _sparks.Clear();
        _sparks.AddRange(sparks);
    }

    internal void Aim(ulong mob, int spawnRange, int crowdRange)
    {
        SpawnRange = spawnRange;
        _crowdRange = crowdRange;
        SetEntityId(EntityIO.GetKey(mob));
    }

    private void Smoulder()
    {
        if (!HasMob())
            return;
        Level level = GetLevel();
        BlockPos pos = GetPos();
        double x = pos.X + level.Random.NextDouble();
        double y = pos.Y + level.Random.NextDouble();
        double z = pos.Z + level.Random.NextDouble();
        foreach (ParticleType spark in _sparks)
            level.AddParticle(spark, x, y, z, 0.0, 0.0, 0.0, Array.Empty<int>());
        if (Delay > 0)
            --Delay;
        MoSpin = Spin;
        Spin = (Spin + SpinSpeed / (Delay + SpinRest)) % FullTurn;
    }

    private void Work()
    {
        if (Delay <= -1)
            ResetDelay();
        _spots.Scan(GetLevel(), GetPos(), SpawnRange, SpawnCount);
        if (Delay > 0)
            --Delay;
        else if (_spots.Found.Count > 0)
            SpawnAll();
        else if (Delay == 0)
            --Delay;
    }

    private void SpawnAll()
    {
        bool hasSpawned = false;
        foreach (BlockPos spot in _spots.Found)
        {
            SpawnOutcome outcome = Spawn(spot);
            if (outcome == SpawnOutcome.Refused)
            {
                ResetDelay();
                return;
            }

            hasSpawned |= outcome == SpawnOutcome.Spawned;
        }

        _spots.Clear();
        if (!hasSpawned)
            return;
        BlockPos pos = GetPos();
        Spark(pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5, 1.0, 1.0);
        ResetDelay();
    }

    private SpawnOutcome Spawn(BlockPos spot)
    {
        Level level = GetLevel();
        Entity entity = OldChunkStorage.LoadEntity(NextSpawnData.Tag, level, spot.X + 0.5, spot.Y, spot.Z + 0.5, false);
        if (entity == null)
            return SpawnOutcome.Refused;
        entity.MoveTo(spot.X + 0.5, spot.Y, spot.Z + 0.5, level.Random.NextFloat() * FullTurn, 0.0f);
        var mob = entity as Mob;
        if (mob != null && !(mob.CheckSpawnRules() && mob.CheckSpawnObstruction()))
            return Drop(entity, SpawnOutcome.Blocked);
        if (IsCrowded(entity))
            return Drop(entity, SpawnOutcome.Refused);
        if (mob != null && NextSpawnData.Tag.Size() == 1)
            mob.FinalizeMobSpawn(level.GetCurrentDifficultyAt(spot), null, "");
        _spots.Restart(GetPos());
        OldChunkStorage.AddEntityToWorld(entity, level);
        Spark(entity.X, entity.Y + entity.BbHeight * 0.5, entity.Z, entity.BbWidth * 0.5, entity.BbHeight * 0.5);
        mob?.SpawnAnim();
        return SpawnOutcome.Spawned;
    }

    private static SpawnOutcome Drop(Entity entity, SpawnOutcome outcome)
    {
        Level.ReleaseDropped(entity);
        return outcome;
    }

    private bool IsCrowded(Entity entity)
    {
        BlockPos pos = GetPos();
        AABB box = AABB.NewTemp(pos.X, pos.Y, pos.Z, pos.X + 1, pos.Y + 1, pos.Z + 1).Grow(_crowdRange);
        return GetLevel().GetEntitiesOfClass(((object)entity).GetType(), box).Count >= MaxNearbyEntities;
    }

    private void Spark(double x, double y, double z, double width, double height)
    {
        foreach (ParticleType spark in _sparks)
            ((ServerLevel)GetLevel()).SendParticles(spark, false, x, y, z, Burst, width, height, width, 0.0,
                Array.Empty<int>());
    }
}
